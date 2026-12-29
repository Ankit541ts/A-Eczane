using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace Eczane_Yönetim_Uygulaması
{
    internal class HastaVeritabani
    {
        
        public static List<Hasta> HastalariGetir()
        {
            List<Hasta> hastalar = new List<Hasta>();

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"SELECT HastaID, TCKimlikNo, Ad, Soyad,
                                DogumTarihi, Telefon, Cinsiyet, Adres, KayitTarihi
                                FROM Hastalar";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            Hasta hasta = new Hasta();

                            hasta.HastaID = Convert.ToInt32(okuyucu["HastaID"]);
                            hasta.TCKimlikNo = okuyucu["TCKimlikNo"].ToString();
                            hasta.Ad = okuyucu["Ad"].ToString();
                            hasta.Soyad = okuyucu["Soyad"].ToString();
                            hasta.DogumTarihi = Convert.ToDateTime(okuyucu["DogumTarihi"]);
                            hasta.Telefon = okuyucu["Telefon"] == DBNull.Value ? "" : okuyucu["Telefon"].ToString();
                            hasta.Cinsiyet = okuyucu["Cinsiyet"] == DBNull.Value ? "" : okuyucu["Cinsiyet"].ToString();
                            hasta.Adres = okuyucu["Adres"] == DBNull.Value ? "" : okuyucu["Adres"].ToString();
                            hasta.KayitTarihi = Convert.ToDateTime(okuyucu["KayitTarihi"]);

                            hastalar.Add(hasta);
                        }
                    }
                }
            }

            return hastalar;
        }


        
        public static int HastaEkle(Hasta hasta)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"INSERT INTO Hastalar
                                (TCKimlikNo, Ad, Soyad, DogumTarihi,
                                 Telefon, Cinsiyet, Adres, KayitTarihi)
                                OUTPUT INSERTED.HastaID
                                VALUES
                                (@TCKimlikNo, @Ad, @Soyad, @DogumTarihi,
                                 @Telefon, @Cinsiyet, @Adres, @KayitTarihi)";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@TCKimlikNo", hasta.TCKimlikNo);
                    komut.Parameters.AddWithValue("@Ad", hasta.Ad);
                    komut.Parameters.AddWithValue("@Soyad", hasta.Soyad);
                    komut.Parameters.AddWithValue("@DogumTarihi", hasta.DogumTarihi);
                    komut.Parameters.AddWithValue("@Telefon", string.IsNullOrWhiteSpace(hasta.Telefon) ? DBNull.Value : hasta.Telefon);
                    komut.Parameters.AddWithValue("@Cinsiyet", string.IsNullOrWhiteSpace(hasta.Cinsiyet) ? DBNull.Value : hasta.Cinsiyet);
                    komut.Parameters.AddWithValue("@Adres", string.IsNullOrWhiteSpace(hasta.Adres) ? DBNull.Value : hasta.Adres);
                    komut.Parameters.AddWithValue("@KayitTarihi", hasta.KayitTarihi);

                    baglanti.Open();

                    return Convert.ToInt32(komut.ExecuteScalar());
                }
            }
        }


        
        public static void HastaGuncelle(Hasta hasta)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"UPDATE Hastalar SET
                        Ad = @Ad,
                        Soyad = @Soyad,
                        DogumTarihi = @DogumTarihi,
                        Telefon = @Telefon,
                        Cinsiyet = @Cinsiyet,
                        Adres = @Adres,
                        KayitTarihi = @KayitTarihi
                        WHERE HastaID = @HastaID";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@HastaID", hasta.HastaID);
                    komut.Parameters.AddWithValue("@Ad", hasta.Ad);
                    komut.Parameters.AddWithValue("@Soyad", hasta.Soyad);
                    komut.Parameters.AddWithValue("@DogumTarihi", hasta.DogumTarihi);
                    komut.Parameters.AddWithValue("@Telefon",
                        string.IsNullOrWhiteSpace(hasta.Telefon) ? DBNull.Value : hasta.Telefon);
                    komut.Parameters.AddWithValue("@Cinsiyet",
                        string.IsNullOrWhiteSpace(hasta.Cinsiyet) ? DBNull.Value : hasta.Cinsiyet);
                    komut.Parameters.AddWithValue("@Adres",
                        string.IsNullOrWhiteSpace(hasta.Adres) ? DBNull.Value : hasta.Adres);
                    komut.Parameters.AddWithValue("@KayitTarihi", hasta.KayitTarihi);

                    baglanti.Open();

                    int etkilenenSatir = komut.ExecuteNonQuery();

                    if (etkilenenSatir == 0)
                    {
                        throw new Exception("Güncellenecek hasta kaydı veritabanında bulunamadı.");
                    }
                }
            }
        }


        
        public static DataTable HastaReceteleriniGetir(int hastaID)
        {
            DataTable tablo = new DataTable();

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT
                        ReceteID,
                        DoktorAdi,
                        ReceteTarihi,
                        ReceteTuru,
                        ReceteDurumu,
                        Aciklama
                    FROM Receteler
                    WHERE HastaID = @HastaID
                    ORDER BY ReceteTarihi DESC";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@HastaID", hastaID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }
                }
            }

            return tablo;
        }


        
        public static DataTable HastaIlacGecmisiniGetir(int hastaID)
        {
            DataTable tablo = new DataTable();

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT
                        i.IlacKodu,
                        i.IlacAdi,
                        rd.Adet AS Miktar,
                        r.ReceteTarihi AS ReceteTarih,
                        rd.KullanimSuresi,
                        rd.TeslimDurumu
                    FROM Receteler r
                    INNER JOIN ReceteDetay rd
                        ON r.ReceteID = rd.ReceteID
                    INNER JOIN Ilaclar i
                        ON rd.IlacID = i.IlacID
                    WHERE r.HastaID = @HastaID
                    ORDER BY r.ReceteTarihi DESC";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@HastaID", hastaID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }
                }
            }

            return tablo;
        }
    }
}