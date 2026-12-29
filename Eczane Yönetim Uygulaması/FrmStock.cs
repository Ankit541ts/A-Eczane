using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmStock : Form
    {
        private List<Ilac> ilacListesi = new List<Ilac>();

        public FrmStock()
        {
            InitializeComponent();
        }

        private void lblExpiredMedicineTitle_Click(object sender, EventArgs e)
        {
        }

        private void pnlStockMain_Paint(object sender, PaintEventArgs e)
        {
        }

       
        private void StokListesiniGuncelle()
        {
            try
            {
                ilacListesi = IlacVeritabani.IlaclariGetir();

                dgvStock.Rows.Clear();

                List<Ilac> filtreliIlaclar = new List<Ilac>(ilacListesi);

                
                string aranan = txtStockSearch.Text.Trim();

                if (!string.IsNullOrWhiteSpace(aranan))
                {
                    filtreliIlaclar.RemoveAll(ilac =>
                        !(ilac.IlacAdi ?? "").Contains(
                            aranan,
                            StringComparison.CurrentCultureIgnoreCase) &&
                        !(ilac.IlacKodu ?? "").Contains(
                            aranan,
                            StringComparison.CurrentCultureIgnoreCase) &&
                        !(ilac.Barkod ?? "").Contains(
                            aranan,
                            StringComparison.CurrentCultureIgnoreCase)
                    );
                }

                
                switch (cmbStockFilter.SelectedIndex)
                {
                    case 1:
                        filtreliIlaclar.Sort((a, b) =>
                            a.StokMiktari.CompareTo(b.StokMiktari));
                        break;

                    case 2:
                        filtreliIlaclar.Sort((a, b) =>
                            b.StokMiktari.CompareTo(a.StokMiktari));
                        break;

                    case 3:
                        filtreliIlaclar.Sort((a, b) =>
                            a.SonKullanmaTarihi.CompareTo(b.SonKullanmaTarihi));
                        break;

                    case 4:
                        filtreliIlaclar.Sort((a, b) =>
                            b.SonKullanmaTarihi.CompareTo(a.SonKullanmaTarihi));
                        break;

                    case 5:
                        filtreliIlaclar.Sort((a, b) =>
                            string.Compare(
                                a.IlacAdi,
                                b.IlacAdi,
                                StringComparison.CurrentCultureIgnoreCase));
                        break;

                    case 6:
                        filtreliIlaclar.RemoveAll(ilac =>
                            ilac.StokMiktari > ilac.MinimumStokSeviyesi);
                        break;

                    case 7:
                        filtreliIlaclar.RemoveAll(ilac =>
                            ilac.SonKullanmaTarihi.Date >= DateTime.Today);
                        break;
                }

                
                foreach (Ilac ilac in filtreliIlaclar)
                {
                    dgvStock.Rows.Add(
                        ilac.IlacID,
                        ilac.IlacKodu,
                        ilac.IlacAdi,
                        ilac.Barkod,
                        ilac.Kategori,
                        ilac.SatisFiyati.ToString("N2") + " TL",
                        ilac.StokMiktari,
                        ilac.SonKullanmaTarihi.ToShortDateString(),
                        ilac.MinimumStokSeviyesi
                    );
                }

                int toplamIlac = 0;
                int toplamStok = 0;
                int kritikStok = 0;
                int miadiDolmus = 0;

                foreach (Ilac ilac in ilacListesi)
                {
                    toplamIlac++;
                    toplamStok += ilac.StokMiktari;

                    if (ilac.StokMiktari <= ilac.MinimumStokSeviyesi)
                        kritikStok++;

                    if (ilac.SonKullanmaTarihi.Date < DateTime.Today)
                        miadiDolmus++;
                }

                lblTotalMedicineValue.Text = toplamIlac.ToString();
                lblTotalStockQuantityValue.Text = toplamStok.ToString();
                lblCriticalStockValue.Text = kritikStok.ToString();
                lblExpiredMedicineValue.Text = miadiDolmus.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void FrmStock_Load(object sender, EventArgs e)
        {
            StokListesiniGuncelle();
        }

        private void txtStockSearch_TextChanged(object sender, EventArgs e)
        {
            StokListesiniGuncelle();
        }

        private void cmbStockFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            StokListesiniGuncelle();
        }

        
        private void btnAddStockMedicine_Click(object sender, EventArgs e)
        {
            FrmStockMedicine frm = new FrmStockMedicine();

            if (frm.ShowDialog() == DialogResult.OK)
                StokListesiniGuncelle();
        }

        
        private void btnEditStockMedicine_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz ilacı seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvStock.SelectedRows[0].Cells[0].Value
            );

            Ilac secilenIlac = ilacListesi.Find(x => x.IlacID == ilacID);

            if (secilenIlac == null)
            {
                MessageBox.Show("İlaç bulunamadı.");
                return;
            }

            FrmStockMedicine frm = new FrmStockMedicine(secilenIlac);

            if (frm.ShowDialog() == DialogResult.OK)
                StokListesiniGuncelle();
        }

        
        private void btnDeleteStockMedicine_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ilacı seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvStock.SelectedRows[0].Cells[0].Value
            );

            DialogResult sonuc = MessageBox.Show(
                "Seçili ilacı pasife almak istediğinize emin misiniz?",
                "A ECZA - İlaç Pasife Alma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc == DialogResult.Yes)
            {
                try
                {
                    IlacVeritabani.IlacPasifeAl(ilacID);

                    StokListesiniGuncelle();

                    MessageBox.Show("İlaç başarıyla pasife alındı.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İşlem başarısız:\n" + ex.Message);
                }
            }
        }

        
        private void btnStockEntry_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen stok girişi yapılacak ilacı seçiniz.");
                return;
            }

            int ilacID = Convert.ToInt32(
                dgvStock.SelectedRows[0].Cells[0].Value
            );

            string giris = Microsoft.VisualBasic.Interaction.InputBox(
                "Eklenecek stok miktarını giriniz:",
                "A ECZA - Stok Girişi",
                "1"
            );

            if (string.IsNullOrWhiteSpace(giris))
                return;

            int miktar;

            if (!int.TryParse(giris, out miktar) || miktar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir stok miktarı giriniz.");
                return;
            }

            try
            {
                IlacVeritabani.StokEkle(ilacID, miktar);

                StokListesiniGuncelle();

                MessageBox.Show("Stok girişi başarıyla tamamlandı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok girişi başarısız:\n" + ex.Message);
            }
        }

        
        private void btnDeactivateMedicine_Click(object sender, EventArgs e)
        {
            btnDeleteStockMedicine_Click(sender, e);
        }
    }
}