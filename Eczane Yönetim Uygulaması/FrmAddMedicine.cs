using System;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmAddMedicine : Form
    {
        public ReceteIlac EklenenIlac { get; private set; }

        public FrmAddMedicine()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnCancelMedicine_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveMedicine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicineCode.Text) ||
                string.IsNullOrWhiteSpace(txtMedicineUsage.Text) ||
                string.IsNullOrWhiteSpace(txtMedicineDuration.Text))
            {
                MessageBox.Show("Lütfen tüm ilaç bilgilerini doldurunuz.");
                return;
            }

            int miktar;

            if (!int.TryParse(txtMedicineQuantity.Text, out miktar) || miktar <= 0)
            {
                MessageBox.Show("Miktar pozitif bir tam sayı olmalıdır.");
                return;
            }

            try
            {
                
                ReceteIlac ilac = ReceteVeritabani.IlacGetir(
                    txtMedicineCode.Text.Trim()
                );

                if (ilac == null)
                {
                    MessageBox.Show("Bu ilaç koduyla kayıtlı aktif bir ilaç bulunamadı.");
                    return;
                }

                
                ilac.Miktar = miktar;
                ilac.KullanimTalimatı = txtMedicineUsage.Text.Trim();
                ilac.KullanimSuresi = txtMedicineDuration.Text.Trim();
                ilac.TeslimDurumu = "Bekliyor";

                EklenenIlac = ilac;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İlaç bilgisi alınırken hata oluştu:\n" + ex.Message,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void FrmAddMedicine_Load(object sender, EventArgs e)
        {
        }
    }
}