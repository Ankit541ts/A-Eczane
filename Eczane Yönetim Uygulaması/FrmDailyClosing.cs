using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmDailyClosing : Form
    {
        private static bool GunAcikMi = false;
        private static decimal AcilisKasasi = 0;
        private static DateTime AcilisTarihi;

        private decimal nakitSatis;
        private decimal kartSatis;
        private decimal toplamSatis;
        private int islemSayisi;

        public FrmDailyClosing()
        {
            InitializeComponent();

            btnOpenDay.Click += btnOpenDay_Click;
            btnCloseDay.Click += btnCloseDay_Click;

            EkraniGuncelle();
        }

        
        private void GunlukSatislariGetir()
        {
            nakitSatis = 0;
            kartSatis = 0;
            toplamSatis = 0;
            islemSayisi = 0;

            using (SqlConnection baglanti =
                VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT
                        ISNULL(SUM(CASE
                            WHEN OdemeTuru = N'Nakit'
                            THEN ToplamTutar ELSE 0 END), 0) AS NakitSatis,

                        ISNULL(SUM(CASE
                            WHEN OdemeTuru = N'Kart'
                            THEN ToplamTutar ELSE 0 END), 0) AS KartSatis,

                        ISNULL(SUM(ToplamTutar), 0) AS ToplamSatis,

                        COUNT(*) AS IslemSayisi

                    FROM Satislar
                    WHERE SatisTarihi >= @Baslangic
                    AND SatisTarihi < @Bitis";

                using (SqlCommand komut =
                    new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@Baslangic", DateTime.Today);

                    komut.Parameters.AddWithValue(
                        "@Bitis", DateTime.Today.AddDays(1));

                    baglanti.Open();

                    using (SqlDataReader okuyucu =
                        komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            nakitSatis = Convert.ToDecimal(
                                okuyucu["NakitSatis"]);

                            kartSatis = Convert.ToDecimal(
                                okuyucu["KartSatis"]);

                            toplamSatis = Convert.ToDecimal(
                                okuyucu["ToplamSatis"]);

                            islemSayisi = Convert.ToInt32(
                                okuyucu["IslemSayisi"]);
                        }
                    }
                }
            }
        }

        
        private void btnOpenDay_Click(object sender, EventArgs e)
        {
            if (GunAcikMi)
            {
                MessageBox.Show("Bugün için kasa zaten açık.");
                return;
            }

            AcilisKasasi = nudOpeningCash.Value;
            AcilisTarihi = DateTime.Today;
            GunAcikMi = true;

            EkraniGuncelle();

            MessageBox.Show(
                "Gün açılışı başarıyla yapıldı.",
                "A ECZA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        
        private void btnCloseDay_Click(object sender, EventArgs e)
        {
            if (!GunAcikMi)
            {
                MessageBox.Show("Önce gün açılışı yapmalısınız.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Günü kapatmak istediğinize emin misiniz?",
                "Gün Kapanışı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                GunlukSatislariGetir();

                decimal kasaToplami = AcilisKasasi + nakitSatis;

                MessageBox.Show(
                    "GÜN KAPANIŞ RAPORU\n\n" +
                    "Tarih: " + DateTime.Today.ToShortDateString() + "\n" +
                    "Açılış Kasası: " + AcilisKasasi.ToString("N2") + " TL\n" +
                    "Nakit Satış: " + nakitSatis.ToString("N2") + " TL\n" +
                    "Kart Satış: " + kartSatis.ToString("N2") + " TL\n" +
                    "Toplam Satış: " + toplamSatis.ToString("N2") + " TL\n" +
                    "Beklenen Nakit Kasa: " + kasaToplami.ToString("N2") + " TL\n" +
                    "İşlem Sayısı: " + islemSayisi,

                    "A ECZA - Gün Sonu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                GunAcikMi = false;

                EkraniGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gün kapanışı sırasında hata oluştu:\n" + ex.Message);
            }
        }

        
        private void EkraniGuncelle()
        {
            try
            {
                GunlukSatislariGetir();

                lblTotalSales.Text =
                    "Toplam Satış: " + toplamSatis.ToString("N2") + " TL";

                lblCashSales.Text =
                    "Nakit Satış: " + nakitSatis.ToString("N2") + " TL";

                lblCardSales.Text =
                    "Kart Satış: " + kartSatis.ToString("N2") + " TL";

                lblTransactionCount.Text =
                    "İşlem Sayısı: " + islemSayisi;

                lblCashStatus.Text = GunAcikMi
                    ? "Kasa Durumu: Açık"
                    : "Kasa Durumu: Kapalı";

                lblOpeningDate.Text = GunAcikMi
                    ? "İşlem Tarihi: " + AcilisTarihi.ToShortDateString()
                    : "İşlem Tarihi: -";

                nudOpeningCash.Enabled = !GunAcikMi;
                btnOpenDay.Enabled = !GunAcikMi;
                btnCloseDay.Enabled = GunAcikMi;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Günlük satış bilgileri yüklenemedi:\n" + ex.Message);
            }
        }
    }
}