using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace Eczane_Yönetim_Uygulaması
{
    internal class ReceteVeritabani
    {
        
        public static ReceteIlac IlacGetir(string ilacKodu)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT IlacID, IlacKodu, IlacAdi
                    FROM Ilaclar
                    WHERE IlacKodu = @IlacKodu
                    AND AktifMi = 1";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@IlacKodu", ilacKodu);

                    baglanti.Open();

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return new ReceteIlac
                            {
                                IlacID = Convert.ToInt32(okuyucu["IlacID"]),
                                IlacKodu = okuyucu["IlacKodu"].ToString(),
                                IlacAdi = okuyucu["IlacAdi"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        
        public static int ReceteEkle(Recete recete)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    INSERT INTO Receteler
                    (HastaID, DoktorAdi, ReceteTarihi, ReceteTuru, ReceteDurumu)
                    OUTPUT INSERTED.ReceteID
                    VALUES
                    (@HastaID, @DoktorAdi, @ReceteTarihi, @ReceteTuru, @ReceteDurumu)";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@HastaID", recete.HastaID);
                    komut.Parameters.AddWithValue("@DoktorAdi", recete.DoktorAdi);
                    komut.Parameters.AddWithValue("@ReceteTarihi", recete.ReceteTarihi);
                    komut.Parameters.AddWithValue("@ReceteTuru", recete.ReceteTuru);
                    komut.Parameters.AddWithValue("@ReceteDurumu", recete.ReceteDurumu);

                    baglanti.Open();

                    return Convert.ToInt32(komut.ExecuteScalar());
                }
            }
        }

        
        public static void ReceteDetayEkle(int receteID, ReceteIlac ilac)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    INSERT INTO ReceteDetay
                    (ReceteID, IlacID, Adet, KullanimSikligi,
                     KullanimSekli, KullanimSuresi, TeslimDurumu)
                    OUTPUT INSERTED.ReceteDetayID
                    VALUES
                    (@ReceteID, @IlacID, @Adet, @KullanimSikligi,
                     @KullanimSekli, @KullanimSuresi, @TeslimDurumu)";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ReceteID", receteID);
                    komut.Parameters.AddWithValue("@IlacID", ilac.IlacID);
                    komut.Parameters.AddWithValue("@Adet", ilac.Miktar);
                    komut.Parameters.AddWithValue("@KullanimSikligi", "");
                    komut.Parameters.AddWithValue("@KullanimSekli",
                        ilac.KullanimTalimatı ?? "");
                    komut.Parameters.AddWithValue("@KullanimSuresi",
                        ilac.KullanimSuresi ?? "");
                    komut.Parameters.AddWithValue("@TeslimDurumu",
                        ilac.TeslimDurumu ?? "Bekliyor");

                    baglanti.Open();

                    ilac.ReceteDetayID =
                        Convert.ToInt32(komut.ExecuteScalar());
                }
            }
        }

       
        public static string IlacTeslimEt(int receteID, ReceteIlac ilac)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                using (SqlTransaction transaction = baglanti.BeginTransaction())
                {
                    try
                    {
                        
                        string stokSorgusu = @"
                            UPDATE Ilaclar
                            SET StokMiktari = StokMiktari - @Adet
                            WHERE IlacID = @IlacID
                            AND AktifMi = 1
                            AND StokMiktari >= @Adet";

                        using (SqlCommand stokKomut =
                            new SqlCommand(stokSorgusu, baglanti, transaction))
                        {
                            stokKomut.Parameters.AddWithValue("@Adet", ilac.Miktar);
                            stokKomut.Parameters.AddWithValue("@IlacID", ilac.IlacID);

                            int etkilenenSatir = stokKomut.ExecuteNonQuery();

                            if (etkilenenSatir != 1)
                            {
                                throw new InvalidOperationException(
                                    "Yeterli stok bulunmuyor veya ilaç aktif değil."
                                );
                            }
                        }

                        
                        string teslimSorgusu = @"
                            UPDATE ReceteDetay
                            SET TeslimDurumu = N'Teslim Edildi'
                            WHERE ReceteDetayID = @DetayID
                            AND ReceteID = @ReceteID
                            AND TeslimDurumu = N'Bekliyor'";

                        using (SqlCommand teslimKomut =
                            new SqlCommand(teslimSorgusu, baglanti, transaction))
                        {
                            teslimKomut.Parameters.AddWithValue(
                                "@DetayID", ilac.ReceteDetayID);

                            teslimKomut.Parameters.AddWithValue(
                                "@ReceteID", receteID);

                            int etkilenenSatir = teslimKomut.ExecuteNonQuery();

                            if (etkilenenSatir != 1)
                            {
                                throw new InvalidOperationException(
                                    "Bu ilaç zaten teslim edilmiş veya reçete kaydı bulunamadı."
                                );
                            }
                        }

                        
                        string durumSorgusu = @"
                            SELECT COUNT(*)
                            FROM ReceteDetay
                            WHERE ReceteID = @ReceteID
                            AND TeslimDurumu <> N'Teslim Edildi'";

                        int bekleyenIlac;

                        using (SqlCommand durumKomut =
                            new SqlCommand(durumSorgusu, baglanti, transaction))
                        {
                            durumKomut.Parameters.AddWithValue("@ReceteID", receteID);

                            bekleyenIlac =
                                Convert.ToInt32(durumKomut.ExecuteScalar());
                        }

                        string yeniDurum = bekleyenIlac == 0
                            ? "Tamamlandı"
                            : "Kısmi Teslim Edildi";

                        
                        string receteSorgusu = @"
                            UPDATE Receteler
                            SET ReceteDurumu = @Durum
                            WHERE ReceteID = @ReceteID";

                        using (SqlCommand receteKomut =
                            new SqlCommand(receteSorgusu, baglanti, transaction))
                        {
                            receteKomut.Parameters.AddWithValue("@Durum", yeniDurum);
                            receteKomut.Parameters.AddWithValue("@ReceteID", receteID);

                            receteKomut.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return yeniDurum;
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