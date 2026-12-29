using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Eczane_Yönetim_Uygulaması
{
    internal class IlacVeritabani
    {
        
        public static List<Ilac> IlaclariGetir()
        {
            List<Ilac> liste = new List<Ilac>();

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT IlacID, IlacKodu, IlacAdi, Barkod,
                           Kategori, BirimFiyat, StokMiktari,
                           MinimumStok, SonKullanmaTarihi, AktifMi
                    FROM Ilaclar
                    WHERE AktifMi = 1";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            Ilac ilac = new Ilac
                            {
                                IlacID = Convert.ToInt32(okuyucu["IlacID"]),
                                IlacKodu = okuyucu["IlacKodu"].ToString(),
                                IlacAdi = okuyucu["IlacAdi"].ToString(),
                                Barkod = okuyucu["Barkod"].ToString(),
                                Kategori = okuyucu["Kategori"].ToString(),
                                SatisFiyati = Convert.ToDecimal(okuyucu["BirimFiyat"]),
                                StokMiktari = Convert.ToInt32(okuyucu["StokMiktari"]),
                                MinimumStokSeviyesi = Convert.ToInt32(okuyucu["MinimumStok"]),
                                SonKullanmaTarihi = Convert.ToDateTime(okuyucu["SonKullanmaTarihi"]),
                                AktifMi = Convert.ToBoolean(okuyucu["AktifMi"])
                            };

                            liste.Add(ilac);
                        }
                    }
                }
            }

            return liste;
        }

        
        public static void IlacEkle(Ilac ilac)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    INSERT INTO Ilaclar
                    (IlacKodu, IlacAdi, Barkod, Kategori,
                     BirimFiyat, StokMiktari, MinimumStok,
                     SonKullanmaTarihi, AktifMi, KayitTarihi)
                    VALUES
                    (@Kod, @Ad, @Barkod, @Kategori,
                     @Fiyat, @Stok, @MinimumStok,
                     @SKT, 1, GETDATE())";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Kod", ilac.IlacKodu);
                    komut.Parameters.AddWithValue("@Ad", ilac.IlacAdi);
                    komut.Parameters.AddWithValue("@Barkod", ilac.Barkod);
                    komut.Parameters.AddWithValue("@Kategori", ilac.Kategori);
                    komut.Parameters.AddWithValue("@Fiyat", ilac.SatisFiyati);
                    komut.Parameters.AddWithValue("@Stok", ilac.StokMiktari);
                    komut.Parameters.AddWithValue("@MinimumStok", ilac.MinimumStokSeviyesi);
                    komut.Parameters.AddWithValue("@SKT", ilac.SonKullanmaTarihi);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }
        }

        
        public static void IlacGuncelle(Ilac ilac)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    UPDATE Ilaclar
                    SET IlacKodu = @Kod,
                        IlacAdi = @Ad,
                        Barkod = @Barkod,
                        Kategori = @Kategori,
                        BirimFiyat = @Fiyat,
                        StokMiktari = @Stok,
                        SonKullanmaTarihi = @SKT
                    WHERE IlacID = @ID";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ID", ilac.IlacID);
                    komut.Parameters.AddWithValue("@Kod", ilac.IlacKodu);
                    komut.Parameters.AddWithValue("@Ad", ilac.IlacAdi);
                    komut.Parameters.AddWithValue("@Barkod", ilac.Barkod);
                    komut.Parameters.AddWithValue("@Kategori", ilac.Kategori);
                    komut.Parameters.AddWithValue("@Fiyat", ilac.SatisFiyati);
                    komut.Parameters.AddWithValue("@Stok", ilac.StokMiktari);
                    komut.Parameters.AddWithValue("@SKT", ilac.SonKullanmaTarihi);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }
        }

        
        public static void StokEkle(int ilacID, int miktar)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    UPDATE Ilaclar
                    SET StokMiktari = StokMiktari + @Miktar
                    WHERE IlacID = @ID AND AktifMi = 1";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ID", ilacID);
                    komut.Parameters.AddWithValue("@Miktar", miktar);

                    baglanti.Open();

                    if (komut.ExecuteNonQuery() != 1)
                        throw new Exception("Stok güncellenemedi.");
                }
            }
        }

        
        public static void IlacPasifeAl(int ilacID)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    UPDATE Ilaclar
                    SET AktifMi = 0
                    WHERE IlacID = @ID";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ID", ilacID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}