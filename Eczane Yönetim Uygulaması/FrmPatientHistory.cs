using System;
using System.Data;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmPatientHistory : Form
    {
        private Hasta gecmisHastasi;

        public FrmPatientHistory()
        {
            InitializeComponent();
        }

        public FrmPatientHistory(Hasta hasta) : this()
        {
            gecmisHastasi = hasta;

            lblHistoryPatientName.Text =
                "Hasta Adı Soyadı: " + hasta.Ad + " " + hasta.Soyad;

            lblHistoryPatientTC.Text =
                "T.C. Kimlik No: " + hasta.TCKimlikNo;
        }

        private void pnlMedicineDeliveryHistory_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmPatientHistory_Load(object sender, EventArgs e)
        {
            dgvPrescriptionHistory.Rows.Clear();
            dvgMedicineDeliveryHistory.Rows.Clear();

            if (gecmisHastasi == null)
                return;

            try
            {
               
                DataTable receteler =
                    HastaVeritabani.HastaReceteleriniGetir(gecmisHastasi.HastaID);

                foreach (DataRow satir in receteler.Rows)
                {
                    dgvPrescriptionHistory.Rows.Add(
                        satir["ReceteID"],
                        satir["DoktorAdi"],
                        Convert.ToDateTime(satir["ReceteTarihi"]).ToShortDateString(),
                        satir["ReceteTuru"],
                        satir["ReceteDurumu"],
                        satir["Aciklama"] == DBNull.Value ? "" : satir["Aciklama"].ToString()
                    );
                }

                
                DataTable ilaclar =
                    HastaVeritabani.HastaIlacGecmisiniGetir(gecmisHastasi.HastaID);

                foreach (DataRow satir in ilaclar.Rows)
                {
                    dvgMedicineDeliveryHistory.Rows.Add(
                        satir["IlacKodu"],
                        satir["IlacAdi"],
                        satir["Miktar"],
                        Convert.ToDateTime(satir["ReceteTarih"]).ToShortDateString(),
                        satir["KullanimSuresi"],
                        satir["TeslimDurumu"]
                    );
                }

                if (receteler.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Bu hastaya ait kayıtlı reçete bulunamadı.",
                        "A ECZA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hasta geçmişi yüklenirken bir hata oluştu:\n\n" + ex.Message,
                    "A ECZA - Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dvgMedicineDeliveryHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}