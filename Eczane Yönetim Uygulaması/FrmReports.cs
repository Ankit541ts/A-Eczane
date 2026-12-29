using System;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private void RaporOlustur()
        {
            if (cmbReportType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen rapor türü seçiniz.");
                return;
            }

            DateTime baslangic = dtpReportStartDate.Value.Date;
            DateTime bitis = dtpReportEndDat.Value.Date;

            if (baslangic > bitis)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz.");
                return;
            }

            dgvReports.Rows.Clear();
            dgvReports.Columns.Clear();

            try
            {
                if (cmbReportType.SelectedIndex == 0)
                    SatisRaporuGetir(baslangic, bitis);

                else if (cmbReportType.SelectedIndex == 1)
                    StokRaporuGetir();

                else if (cmbReportType.SelectedIndex == 2)
                    SatinAlmaRaporuGetir(baslangic, bitis);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Rapor oluşturulurken hata oluştu:\n" + ex.Message,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SatisRaporuGetir(DateTime baslangic, DateTime bitis)
        {
            dgvReports.Columns.Add("SatisNo", "Satış No");
            dgvReports.Columns.Add("Tarih", "Satış Tarihi");
            dgvReports.Columns.Add("Odeme", "Ödeme Türü");
            dgvReports.Columns.Add("UrunSayisi", "Ürün Sayısı");
            dgvReports.Columns.Add("Tutar", "Toplam Tutar");

            decimal toplam = 0;
            int satisSayisi = 0;

            using (SqlConnection baglanti =
                VeritabaniBaglantisi.BaglantiOlustur())
            {
                string sorgu = @"
                    SELECT
                        s.SatisID,
                        s.SatisTarihi,
                        s.OdemeTuru,
                        ISNULL(SUM(sd.Adet), 0) AS UrunSayisi,
                        s.ToplamTutar
                    FROM Satislar s
                    LEFT JOIN SatisDetay sd ON s.SatisID = sd.SatisID
                    WHERE s.SatisTarihi >= @Baslangic
                    AND s.SatisTarihi < @Bitis
                    GROUP BY
                        s.SatisID,
                        s.SatisTarihi,
                        s.OdemeTuru,
                        s.ToplamTutar
                    ORDER BY s.SatisTarihi DESC";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Baslangic", baslangic);
                    komut.Parameters.AddWithValue("@Bitis", bitis.AddDays(1));

                    baglanti.Open();

                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            decimal tutar = Convert.ToDecimal(okuyucu["ToplamTutar"]);

                            dgvReports.Rows.Add(
                                okuyucu["SatisID"],
                                Convert.ToDateTime(okuyucu["SatisTarihi"]).ToString("dd.MM.yyyy HH:mm"),
                                okuyucu["OdemeTuru"],
                                okuyucu["UrunSayisi"],
                                tutar.ToString("N2") + " TL"
                            );

                            toplam += tutar;
                            satisSayisi++;
                        }
                    }
                }
            }

            lblReportSummary.Text =
                "Satış Sayısı: " + satisSayisi +
                " | Toplam Satış: " + toplam.ToString("N2") + " TL";
        }

        private void StokRaporuGetir()
        {
            dgvReports.Columns.Add("IlacKodu", "İlaç Kodu");
            dgvReports.Columns.Add("IlacAdi", "İlaç Adı");
            dgvReports.Columns.Add("Stok", "Stok Miktarı");
            dgvReports.Columns.Add("Minimum", "Minimum Stok");
            dgvReports.Columns.Add("SonKullanma", "Son Kullanma Tarihi");

            var ilaclar = IlacVeritabani.IlaclariGetir();

            foreach (var ilac in ilaclar)
            {
                dgvReports.Rows.Add(
                    ilac.IlacKodu,
                    ilac.IlacAdi,
                    ilac.StokMiktari,
                    ilac.MinimumStokSeviyesi,
                    ilac.SonKullanmaTarihi.ToShortDateString()
                );
            }

            int toplamStok = ilaclar.Sum(x => x.StokMiktari);

            int kritikStok = ilaclar.Count(
                x => x.StokMiktari <= x.MinimumStokSeviyesi
            );

            lblReportSummary.Text =
                "İlaç Sayısı: " + ilaclar.Count +
                " | Toplam Stok: " + toplamStok +
                " | Kritik Stok: " + kritikStok;
        }

        private void SatinAlmaRaporuGetir(DateTime baslangic, DateTime bitis)
        {
            dgvReports.Columns.Add("SiparisNo", "Sipariş No");
            dgvReports.Columns.Add("Tedarikci", "Tedarikçi");
            dgvReports.Columns.Add("Ilac", "İlaç");
            dgvReports.Columns.Add("Miktar", "Miktar");
            dgvReports.Columns.Add("Tarih", "Sipariş Tarihi");
            dgvReports.Columns.Add("Durum", "Sipariş Durumu");

            var siparisler = VeriDeposu.SatinalmaSiparisleri
                .Where(x => x.SiparisTarihi.Date >= baslangic &&
                            x.SiparisTarihi.Date <= bitis)
                .ToList();

            foreach (var siparis in siparisler)
            {
                dgvReports.Rows.Add(
                    siparis.SiparisID,
                    siparis.TedarikciAdi,
                    siparis.IlacAdi,
                    siparis.SiparisMiktari,
                    siparis.SiparisTarihi.ToShortDateString(),
                    siparis.SiparisDurumu
                );
            }

            int toplamMiktar = siparisler.Sum(x => x.SiparisMiktari);

            lblReportSummary.Text =
                "Sipariş Sayısı: " + siparisler.Count +
                " | Toplam Sipariş Miktarı: " + toplamMiktar;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            RaporOlustur();
        }

        private void btnGenerateReport_Click_1(object sender, EventArgs e)
        {
            RaporOlustur();
        }

        private void RaporTemizle()
        {
            dgvReports.Rows.Clear();
            dgvReports.Columns.Clear();

            cmbReportType.SelectedIndex = -1;

            lblReportSummary.Text = "Rapor Özeti: Henüz rapor oluşturulmadı.";
        }

        private void btnClearReport_Click(object sender, EventArgs e)
        {
            RaporTemizle();
        }

        private void btnClearReport_Click_1(object sender, EventArgs e)
        {
            RaporTemizle();
        }
    }
}