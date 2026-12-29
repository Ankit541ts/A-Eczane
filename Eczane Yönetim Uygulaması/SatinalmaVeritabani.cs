using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Eczane_Yönetim_Uygulaması
{
    internal class SatinalmaVeritabani
    {
       
        public static List<Tedarikci> TedarikcileriGetir()
        {
            List<Tedarikci> liste = new List<Tedarikci>();

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT TedarikciID, FirmaAdi, Telefon, Adres
                    FROM Tedarikciler
                    WHERE AktifMi = 1
                    ORDER BY FirmaAdi";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            liste.Add(new Tedarikci
                            {
                                TedarikciID = Convert.ToInt32(okuyucu["TedarikciID"]),
                                TedarikciAdi = okuyucu["FirmaAdi"].ToString(),
                                Telefon = okuyucu["Telefon"] == DBNull.Value
                                    ? ""
                                    : okuyucu["Telefon"].ToString(),
                                Adres = okuyucu["Adres"] == DBNull.Value
                                    ? ""
                                    : okuyucu["Adres"].ToString()
                            });
                        }
                    }
                }
            }

            return liste;
        }

        
        public static void TedarikciEkle(Tedarikci tedarikci)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    INSERT INTO Tedarikciler
                    (FirmaAdi, Telefon, Adres)
                    VALUES
                    (@FirmaAdi, @Telefon, @Adres)";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@FirmaAdi", tedarikci.TedarikciAdi);
                    komut.Parameters.AddWithValue("@Telefon", tedarikci.Telefon);
                    komut.Parameters.AddWithValue("@Adres", tedarikci.Adres);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }
        }

        
        public static DataTable SiparisleriGetir()
        {
            DataTable tablo = new DataTable();

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT
                        s.SiparisID,
                        t.FirmaAdi AS TedarikciAdi,
                        i.IlacAdi,
                        sd.SiparisMiktari,
                        s.SiparisTarihi,
                        s.BeklenenTeslimTarihi,
                        s.SiparisDurumu
                    FROM Siparisler s
                    INNER JOIN Tedarikciler t
                        ON s.TedarikciID = t.TedarikciID
                    INNER JOIN SiparisDetay sd
                        ON s.SiparisID = sd.SiparisID
                    INNER JOIN Ilaclar i
                        ON sd.IlacID = i.IlacID
                    ORDER BY s.SiparisID DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(sorgu, baglanti))
                {
                    adapter.Fill(tablo);
                }
            }

            return tablo;
        }

        
        public static int SiparisOlustur(
            int tedarikciID,
            int ilacID,
            int miktar,
            DateTime beklenenTeslimTarihi)
        {
            if (miktar <= 0)
                throw new Exception("Sipariş miktarı sıfırdan büyük olmalıdır.");

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                using (SqlTransaction transaction = baglanti.BeginTransaction())
                {
                    try
                    {
                        int siparisID;

                        string siparisSorgusu = @"
                            INSERT INTO Siparisler
                            (
                                TedarikciID,
                                SiparisTarihi,
                                BeklenenTeslimTarihi,
                                SiparisDurumu,
                                ToplamTutar
                            )
                            OUTPUT INSERTED.SiparisID
                            VALUES
                            (
                                @TedarikciID,
                                GETDATE(),
                                @TeslimTarihi,
                                N'Beklemede',
                                0
                            )";

                        using (SqlCommand komut = new SqlCommand(
                            siparisSorgusu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@TedarikciID", tedarikciID);
                            komut.Parameters.AddWithValue(
                                "@TeslimTarihi",
                                beklenenTeslimTarihi.Date);

                            siparisID = Convert.ToInt32(komut.ExecuteScalar());
                        }

                        

                        string detaySorgusu = @"
                            INSERT INTO SiparisDetay
                            (
                                SiparisID,
                                IlacID,
                                SiparisMiktari,
                                TeslimAlinanMiktar,
                                BirimAlisFiyati
                            )
                            VALUES
                            (
                                @SiparisID,
                                @IlacID,
                                @Miktar,
                                0,
                                0
                            )";

                        using (SqlCommand komut = new SqlCommand(
                            detaySorgusu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@SiparisID", siparisID);
                            komut.Parameters.AddWithValue("@IlacID", ilacID);
                            komut.Parameters.AddWithValue("@Miktar", miktar);

                            komut.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return siparisID;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        
        public static void SiparisTeslimAl(int siparisID)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();

                using (SqlTransaction transaction = baglanti.BeginTransaction())
                {
                    try
                    {
                        int ilacID;
                        int miktar;
                        int teslimAlinan;

                        string kontrolSorgusu = @"
                            SELECT
                                sd.IlacID,
                                sd.SiparisMiktari,
                                sd.TeslimAlinanMiktar
                            FROM SiparisDetay sd
                            INNER JOIN Siparisler s
                                ON sd.SiparisID = s.SiparisID
                            WHERE s.SiparisID = @ID
                            AND s.SiparisDurumu = N'Beklemede'";

                        using (SqlCommand komut = new SqlCommand(
                            kontrolSorgusu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@ID", siparisID);

                            using (SqlDataReader okuyucu = komut.ExecuteReader())
                            {
                                if (!okuyucu.Read())
                                {
                                    throw new Exception(
                                        "Sipariş bulunamadı veya daha önce teslim alınmış.");
                                }

                                ilacID = Convert.ToInt32(okuyucu["IlacID"]);
                                miktar = Convert.ToInt32(okuyucu["SiparisMiktari"]);
                                teslimAlinan = Convert.ToInt32(
                                    okuyucu["TeslimAlinanMiktar"]);
                            }
                        }

                        int eklenecekMiktar = miktar - teslimAlinan;

                        if (eklenecekMiktar <= 0)
                        {
                            throw new Exception(
                                "Teslim alınacak miktar bulunmuyor.");
                        }

                        
                        string stokSorgusu = @"
                            UPDATE Ilaclar
                            SET StokMiktari = StokMiktari + @Miktar
                            WHERE IlacID = @IlacID";

                        using (SqlCommand komut = new SqlCommand(
                            stokSorgusu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue(
                                "@Miktar", eklenecekMiktar);

                            komut.Parameters.AddWithValue("@IlacID", ilacID);

                            if (komut.ExecuteNonQuery() != 1)
                            {
                                throw new Exception(
                                    "İlaç stoğu güncellenemedi.");
                            }
                        }

                        
                        string detayGuncelle = @"
                            UPDATE SiparisDetay
                            SET TeslimAlinanMiktar = SiparisMiktari
                            WHERE SiparisID = @ID";

                        using (SqlCommand komut = new SqlCommand(
                            detayGuncelle, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@ID", siparisID);
                            komut.ExecuteNonQuery();
                        }

                        
                        string siparisGuncelle = @"
                            UPDATE Siparisler
                            SET
                                SiparisDurumu = N'Teslim Alındı',
                                GercekTeslimTarihi = CAST(GETDATE() AS DATE)
                            WHERE SiparisID = @ID";

                        using (SqlCommand komut = new SqlCommand(
                            siparisGuncelle, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@ID", siparisID);
                            komut.ExecuteNonQuery();
                        }

                        transaction.Commit();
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