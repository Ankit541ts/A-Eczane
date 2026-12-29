using System;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmPrescription : Form
    {
        private Hasta? secilenHasta;
        private Recete aktifRecete;
        private int aktifReceteID;

        public FrmPrescription()
        {
            InitializeComponent();
        }

        private void dgvPrescriptionMedicines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        
        private void btnPrescriptionSearch_Click(object sender, EventArgs e)
        {
            string aranan = txtPrescriptionSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                MessageBox.Show("Lütfen hasta T.C. kimlik numarası veya adını giriniz.");
                return;
            }

            try
            {
                secilenHasta = null;
                aktifRecete = null;
                aktifReceteID = 0;

                dgvPrescriptionMedicines.Rows.Clear();

                foreach (Hasta hasta in HastaVeritabani.HastalariGetir())
                {
                    if (hasta.TCKimlikNo == aranan ||
                        (hasta.Ad + " " + hasta.Soyad).IndexOf(
                            aranan,
                            StringComparison.CurrentCultureIgnoreCase) >= 0)
                    {
                        secilenHasta = hasta;
                        break;
                    }
                }

                if (secilenHasta == null)
                {
                    MessageBox.Show("Aradığınız hasta bulunamadı.");
                    return;
                }

                lblPrescriptionPatientTC.Text =
                    "T.C. Kimlik No: " + secilenHasta.TCKimlikNo;

                lblPrescriptionPatientName.Text =
                    "Hasta Adı Soyadı: " + secilenHasta.Ad + " " + secilenHasta.Soyad;

                lblPrescriptionPatientPhone.Text =
                    "Telefon: " + secilenHasta.Telefon;

                MessageBox.Show("Hasta başarıyla bulundu.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hasta aranırken hata oluştu:\n" + ex.Message
                );
            }
        }

        
        private void btnSavePrescription_Click(object sender, EventArgs e)
        {
            if (secilenHasta == null)
            {
                MessageBox.Show("Önce bir hasta aramalısınız.");
                return;
            }

            if (aktifReceteID > 0)
            {
                MessageBox.Show("Bu reçete zaten kaydedilmiş.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDoctorName.Text))
            {
                MessageBox.Show("Doktor adı boş bırakılamaz.");
                return;
            }

            if (cmbPrescriptionType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen reçete türünü seçiniz.");
                return;
            }

            try
            {
                Recete yeniRecete = new Recete
                {
                    HastaID = secilenHasta.HastaID,
                    DoktorAdi = txtDoctorName.Text.Trim(),
                    ReceteTarihi = dtpPrescriptionDate.Value,
                    ReceteTuru = cmbPrescriptionType.Text,
                    ReceteDurumu = "Hazırlanıyor"
                };

                aktifReceteID = ReceteVeritabani.ReceteEkle(yeniRecete);

                yeniRecete.ReceteID = aktifReceteID;
                aktifRecete = yeniRecete;

                MessageBox.Show(
                    "Reçete başarıyla kaydedildi.\nReçete No: " + aktifReceteID,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Reçete kaydedilirken hata oluştu:\n" + ex.Message
                );
            }
        }

        
        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            if (aktifRecete == null || aktifReceteID <= 0)
            {
                MessageBox.Show("Önce reçeteyi kaydetmelisiniz.");
                return;
            }

            FrmAddMedicine frm = new FrmAddMedicine();

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                ReceteIlac yeniIlac = frm.EklenenIlac;

                if (yeniIlac == null)
                    return;

                try
                {
                   
                    ReceteVeritabani.ReceteDetayEkle(
                        aktifReceteID,
                        yeniIlac
                    );

                    
                    aktifRecete.Ilaclar.Add(yeniIlac);

                    dgvPrescriptionMedicines.Rows.Add(
                        yeniIlac.IlacKodu,
                        yeniIlac.IlacAdi,
                        yeniIlac.Miktar,
                        yeniIlac.KullanimTalimatı,
                        yeniIlac.KullanimSuresi,
                        yeniIlac.TeslimDurumu
                    );

                    MessageBox.Show("İlaç reçeteye başarıyla eklendi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "İlaç reçeteye eklenirken hata oluştu:\n" + ex.Message
                    );
                }
            }
        }

        
        private void btnDeliverPrescription_Click(object sender, EventArgs e)
        {
            if (aktifRecete == null || aktifReceteID <= 0)
            {
                MessageBox.Show("Önce bir reçete oluşturmalısınız.");
                return;
            }

            if (dgvPrescriptionMedicines.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen teslim edilecek ilacı seçiniz.");
                return;
            }

            int secilenSatir = dgvPrescriptionMedicines.SelectedRows[0].Index;

            if (secilenSatir < 0 ||
                secilenSatir >= aktifRecete.Ilaclar.Count)
            {
                MessageBox.Show("Geçerli bir ilaç seçiniz.");
                return;
            }

            ReceteIlac ilac = aktifRecete.Ilaclar[secilenSatir];

            if (ilac.TeslimDurumu == "Teslim Edildi")
            {
                MessageBox.Show("Bu ilaç zaten teslim edilmiş.");
                return;
            }

            DialogResult onay = MessageBox.Show(
                ilac.IlacAdi + " adlı ilaçtan " + ilac.Miktar +
                " adet teslim edilecek.\nStok miktarı azaltılacak. Onaylıyor musunuz?",
                "İlaç Teslim Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
                return;

            try
            {
                string yeniDurum = ReceteVeritabani.IlacTeslimEt(
                    aktifReceteID,
                    ilac
                );

                ilac.TeslimDurumu = "Teslim Edildi";

                dgvPrescriptionMedicines.Rows[secilenSatir]
                    .Cells["colMedicineDeliveryStatus"].Value = "Teslim Edildi";

                aktifRecete.ReceteDurumu = yeniDurum;

                MessageBox.Show(
                    "İlaç teslim edildi.\nStok miktarı güncellendi.\nReçete durumu: " + yeniDurum,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İlaç teslim işlemi gerçekleştirilemedi:\n" + ex.Message,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        
        private void btnPatientHistory_Click(object sender, EventArgs e)
        {
            if (secilenHasta == null)
            {
                MessageBox.Show("Önce bir hasta aramalısınız.");
                return;
            }

            FrmPatientHistory frm = new FrmPatientHistory(secilenHasta);
            frm.ShowDialog(this);
        }

        private void FrmPrescription_Load(object sender, EventArgs e)
        {
        }
    }
}