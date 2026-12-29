using System;
using System.Data;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmPurchasing : Form
    {
        public FrmPurchasing()
        {
            InitializeComponent();
        }

        private void FrmPurchasing_Load(object sender, EventArgs e)
        {
            try
            {
                TedarikciListesiniGuncelle();
                IlacListesiniGuncelle();
                SiparisListesiniGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satın alma bilgileri yüklenemedi:\n" + ex.Message);
            }
        }

        private void TedarikciListesiniGuncelle()
        {
            cmbOrderSupplier.DataSource = null;
            cmbOrderSupplier.DataSource = SatinalmaVeritabani.TedarikcileriGetir();
            cmbOrderSupplier.DisplayMember = "TedarikciAdi";
            cmbOrderSupplier.ValueMember = "TedarikciID";
            cmbOrderSupplier.SelectedIndex = -1;
        }

        private void IlacListesiniGuncelle()
        {
            cmbOrderMedicine.DataSource = null;
            cmbOrderMedicine.DataSource = IlacVeritabani.IlaclariGetir();
            cmbOrderMedicine.DisplayMember = "IlacAdi";
            cmbOrderMedicine.ValueMember = "IlacID";
            cmbOrderMedicine.SelectedIndex = -1;
        }

        private void SiparisListesiniGuncelle()
        {
            dgvPurchasingOrders.Rows.Clear();

            DataTable tablo = SatinalmaVeritabani.SiparisleriGetir();

            foreach (DataRow satir in tablo.Rows)
            {
                dgvPurchasingOrders.Rows.Add(
                    satir["SiparisID"],
                    satir["TedarikciAdi"],
                    satir["IlacAdi"],
                    satir["SiparisMiktari"],
                    Convert.ToDateTime(satir["SiparisTarihi"]).ToShortDateString(),
                    Convert.ToDateTime(satir["BeklenenTeslimTarihi"]).ToShortDateString(),
                    satir["SiparisDurumu"]
                );
            }
        }

        private void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text) ||
                string.IsNullOrWhiteSpace(txtSupplierPhone.Text) ||
                string.IsNullOrWhiteSpace(txtSupplierAddress.Text))
            {
                MessageBox.Show("Lütfen tüm tedarikçi bilgilerini doldurunuz.");
                return;
            }

            try
            {
                Tedarikci yeniTedarikci = new Tedarikci
                {
                    TedarikciAdi = txtSupplierName.Text.Trim(),
                    Telefon = txtSupplierPhone.Text.Trim(),
                    Adres = txtSupplierAddress.Text.Trim()
                };

                SatinalmaVeritabani.TedarikciEkle(yeniTedarikci);

                TedarikciListesiniGuncelle();

                txtSupplierName.Clear();
                txtSupplierPhone.Clear();
                txtSupplierAddress.Clear();

                MessageBox.Show(
                    "Tedarikçi başarıyla kaydedildi.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tedarikçi kaydedilemedi:\n" + ex.Message);
            }
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbOrderSupplier.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir tedarikçi seçiniz.");
                return;
            }

            if (cmbOrderMedicine.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen sipariş edilecek ilacı seçiniz.");
                return;
            }

            if (nudOrderQuantity.Value <= 0)
            {
                MessageBox.Show("Sipariş miktarı sıfırdan büyük olmalıdır.");
                return;
            }

            try
            {
                Tedarikci tedarikci = cmbOrderSupplier.SelectedItem as Tedarikci;
                Ilac ilac = cmbOrderMedicine.SelectedItem as Ilac;

                if (tedarikci == null || ilac == null)
                {
                    MessageBox.Show("Tedarikçi veya ilaç seçimi geçersiz.");
                    return;
                }

                int siparisID = SatinalmaVeritabani.SiparisOlustur(
                    tedarikci.TedarikciID,
                    ilac.IlacID,
                    (int)nudOrderQuantity.Value,
                    dtpExpectedDelivery.Value
                );

                SiparisListesiniGuncelle();

                MessageBox.Show(
                    "Sipariş başarıyla oluşturuldu.\nSipariş No: " + siparisID,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş oluşturulamadı:\n" + ex.Message);
            }
        }

        private void btnReceiveOrder_Click(object sender, EventArgs e)
        {
            if (dgvPurchasingOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen teslim alınacak siparişi seçiniz.");
                return;
            }

            int siparisID = Convert.ToInt32(
                dgvPurchasingOrders.SelectedRows[0].Cells["colOrderID"].Value
            );

            DialogResult cevap = MessageBox.Show(
                "Seçili siparişin tamamını teslim almak istiyor musunuz?",
                "A ECZA - Sipariş Teslim Alma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                SatinalmaVeritabani.SiparisTeslimAl(siparisID);

                SiparisListesiniGuncelle();
                IlacListesiniGuncelle();

                MessageBox.Show(
                    "Sipariş teslim alındı. İlaç stoğu güncellendi.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş teslim alınamadı:\n" + ex.Message);
            }
        }
    }
}