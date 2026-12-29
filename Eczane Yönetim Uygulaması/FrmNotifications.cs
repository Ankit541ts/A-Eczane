using System;
using System.Linq;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmNotifications : Form
    {
        public FrmNotifications()
        {
            InitializeComponent();

            btnRefreshNotifications.Click += btnRefreshNotifications_Click;

            BildirimleriGetir();
        }

        private void btnRefreshNotifications_Click(object sender, EventArgs e)
        {
            BildirimleriGetir();
        }

        private void BildirimleriGetir()
        {
            dgvNotifications.Rows.Clear();
            dgvNotifications.Columns.Clear();

            dgvNotifications.Columns.Add("BildirimTuru", "Bildirim Türü");
            dgvNotifications.Columns.Add("IlacKodu", "İlaç Kodu");
            dgvNotifications.Columns.Add("IlacAdi", "İlaç Adı");
            dgvNotifications.Columns.Add("StokMiktari", "Stok Miktarı");
            dgvNotifications.Columns.Add("SonKullanma", "Son Kullanma Tarihi");
            dgvNotifications.Columns.Add("Aciklama", "Açıklama");

            try
            {
                // İlaçları SQL Server üzerinden getir.
                var ilaclar = IlacVeritabani.IlaclariGetir();

                // Kritik stok bildirimleri
                var kritikIlaclar = ilaclar
                    .Where(x => x.StokMiktari <= x.MinimumStokSeviyesi);

                foreach (var ilac in kritikIlaclar)
                {
                    dgvNotifications.Rows.Add(
                        "Kritik Stok",
                        ilac.IlacKodu,
                        ilac.IlacAdi,
                        ilac.StokMiktari,
                        ilac.SonKullanmaTarihi.ToShortDateString(),
                        "İlaç minimum stok seviyesine ulaştı."
                    );
                }

                // Miadı geçmiş ilaç bildirimleri
                var miadiDolmusIlaclar = ilaclar
                    .Where(x => x.SonKullanmaTarihi.Date < DateTime.Today);

                foreach (var ilac in miadiDolmusIlaclar)
                {
                    dgvNotifications.Rows.Add(
                        "Miadı Dolmuş",
                        ilac.IlacKodu,
                        ilac.IlacAdi,
                        ilac.StokMiktari,
                        ilac.SonKullanmaTarihi.ToShortDateString(),
                        "İlacın son kullanma tarihi geçmiş."
                    );
                }

                // 30 gün içinde miadı dolacak ilaçlar
                var yaklasanMiatlar = ilaclar
                    .Where(x =>
                        x.SonKullanmaTarihi.Date >= DateTime.Today &&
                        x.SonKullanmaTarihi.Date <= DateTime.Today.AddDays(30));

                foreach (var ilac in yaklasanMiatlar)
                {
                    dgvNotifications.Rows.Add(
                        "Yaklaşan Miat",
                        ilac.IlacKodu,
                        ilac.IlacAdi,
                        ilac.StokMiktari,
                        ilac.SonKullanmaTarihi.ToShortDateString(),
                        "İlacın miadı 30 gün içinde dolacak."
                    );
                }

                lblNotificationCount.Text =
                    "Toplam Bildirim: " + dgvNotifications.Rows.Count;

                dgvNotifications.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvNotifications.ReadOnly = true;
                dgvNotifications.AllowUserToAddRows = false;
                dgvNotifications.AllowUserToDeleteRows = false;
                dgvNotifications.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Bildirimler yüklenirken hata oluştu: " + ex.Message,
                    "Bildirim Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}