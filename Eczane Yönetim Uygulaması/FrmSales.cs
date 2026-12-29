using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmSales : Form
    {
        private List<SatisKalemi> sepet = new List<SatisKalemi>();

        public FrmSales()
        {
            InitializeComponent();
        }

        private void FrmSales_Load(object sender, EventArgs e)
        {
            cmbSalesPaymentType.SelectedIndex = -1;
            SepetiGuncelle();
        }

        private void SepetiGuncelle()
        {
            dgvSalesCart.Rows.Clear();

            decimal genelToplam = 0;

            foreach (SatisKalemi urun in sepet)
            {
                dgvSalesCart.Rows.Add(
                    urun.IlacKodu,
                    urun.IlacAdi,
                    urun.BirimFiyat.ToString("N2"),
                    urun.Miktar,
                    urun.Toplam.ToString("N2"),
                    urun.IlacID
                );

                genelToplam += urun.Toplam;
            }

            lblSalesTotal.Text = "Genel Toplam: " + genelToplam.ToString("N2") + " TL";
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            string aranan = txtSalesMedicineSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                MessageBox.Show("Lütfen ilaç adı, kodu veya barkodu giriniz.");
                return;
            }

            try
            {
                List<Ilac> ilaclar = IlacVeritabani.IlaclariGetir();

                Ilac ilac = ilaclar.FirstOrDefault(x =>
                    (x.IlacAdi ?? "").IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.IlacKodu ?? "").IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Barkod ?? "").IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0
                );

                if (ilac == null)
                {
                    MessageBox.Show("Aradığınız ilaç bulunamadı.");
                    return;
                }

                int miktar = (int)nudSalesQuantity.Value;

                SatisKalemi mevcutUrun = sepet.FirstOrDefault(x => x.IlacID == ilac.IlacID);

                int sepettekiMiktar = mevcutUrun == null ? 0 : mevcutUrun.Miktar;

                if (sepettekiMiktar + miktar > ilac.StokMiktari)
                {
                    MessageBox.Show("Yetersiz stok! Mevcut stok: " + ilac.StokMiktari);
                    return;
                }

                if (mevcutUrun == null)
                {
                    SatisKalemi yeniUrun = new SatisKalemi
                    {
                        IlacID = ilac.IlacID,
                        IlacKodu = ilac.IlacKodu,
                        IlacAdi = ilac.IlacAdi,
                        BirimFiyat = ilac.SatisFiyati,
                        Miktar = miktar,
                        Toplam = ilac.SatisFiyati * miktar
                    };

                    sepet.Add(yeniUrun);
                }
                else
                {
                    mevcutUrun.Miktar += miktar;
                    mevcutUrun.Toplam = mevcutUrun.BirimFiyat * mevcutUrun.Miktar;
                }

                SepetiGuncelle();

                txtSalesMedicineSearch.Clear();
                nudSalesQuantity.Value = 1;

                MessageBox.Show("İlaç sepete eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlaç aranırken hata oluştu:\n" + ex.Message);
            }
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvSalesCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen sepetten çıkarmak istediğiniz ürünü seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvSalesCart.SelectedRows[0].Cells["colSalesMedicineID"].Value
            );

            SatisKalemi urun = sepet.FirstOrDefault(x => x.IlacID == ilacID);

            if (urun != null)
            {
                sepet.Remove(urun);
                SepetiGuncelle();

                MessageBox.Show("Ürün sepetten çıkarıldı.");
            }
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (sepet.Count == 0)
            {
                MessageBox.Show("Sepetinizde ürün bulunmuyor.");
                return;
            }

            if (cmbSalesPaymentType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen ödeme türünü seçiniz.");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Satışı tamamlamak istiyor musunuz?",
                "A ECZA - Satış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
                return;

            try
            {
                decimal toplam = sepet.Sum(x => x.Toplam);
                string odemeTuru = cmbSalesPaymentType.Text;

                int satisID = SatisVeritabani.SatisiTamamla(
                    odemeTuru,
                    sepet
                );

                sepet.Clear();
                SepetiGuncelle();

                cmbSalesPaymentType.SelectedIndex = -1;

                MessageBox.Show(
                    "Satış başarıyla tamamlandı!\n\n" +
                    "Satış No: " + satisID + "\n" +
                    "Ödeme Türü: " + odemeTuru + "\n" +
                    "Toplam Tutar: " + toplam.ToString("N2") + " TL",
                    "A ECZA - Satış Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Satış gerçekleştirilemedi:\n" + ex.Message,
                    "A ECZA - Satış Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}