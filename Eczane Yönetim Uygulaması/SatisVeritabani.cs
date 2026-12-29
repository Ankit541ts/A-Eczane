using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Eczane_Yönetim_Uygulaması
{
    internal class SatisVeritabani
    {
        public static int SatisiTamamla(string odemeTuru, List<SatisKalemi> sepet)
        {
            if (sepet == null || sepet.Count == 0)
                throw new Exception("Satış sepeti boş.");

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                using (SqlTransaction transaction = baglanti.BeginTransaction())
                {
                    try
                    {
                        decimal toplamTutar = sepet.Sum(x => x.Toplam);
                        int satisID;

                        string satisSorgusu = @"
                            INSERT INTO Satislar
                            (SatisTarihi, OdemeTuru, ToplamTutar)
                            OUTPUT INSERTED.SatisID
                            VALUES
                            (GETDATE(), @OdemeTuru, @ToplamTutar)";

                        using (SqlCommand komut = new SqlCommand(satisSorgusu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@OdemeTuru", odemeTuru);
                            komut.Parameters.AddWithValue("@ToplamTutar", toplamTutar);

                            satisID = Convert.ToInt32(komut.ExecuteScalar());
                        }

                        foreach (SatisKalemi urun in sepet)
                        {
                            string stokSorgusu = @"
                                UPDATE Ilaclar
                                SET StokMiktari = StokMiktari - @Adet
                                WHERE IlacID = @IlacID
                                AND AktifMi = 1
                                AND StokMiktari >= @Adet";

                            using (SqlCommand komut = new SqlCommand(stokSorgusu, baglanti, transaction))
                            {
                                komut.Parameters.AddWithValue("@IlacID", urun.IlacID);
                                komut.Parameters.AddWithValue("@Adet", urun.Miktar);

                                if (komut.ExecuteNonQuery() != 1)
                                    throw new Exception(urun.IlacAdi + " için yeterli stok bulunmuyor.");
                            }

                            string detaySorgusu = @"
                                INSERT INTO SatisDetay
                                (SatisID, IlacID, Adet, BirimFiyat)
                                VALUES
                                (@SatisID, @IlacID, @Adet, @BirimFiyat)";

                            using (SqlCommand komut = new SqlCommand(detaySorgusu, baglanti, transaction))
                            {
                                komut.Parameters.AddWithValue("@SatisID", satisID);
                                komut.Parameters.AddWithValue("@IlacID", urun.IlacID);
                                komut.Parameters.AddWithValue("@Adet", urun.Miktar);
                                komut.Parameters.AddWithValue("@BirimFiyat", urun.BirimFiyat);

                                komut.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return satisID;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}