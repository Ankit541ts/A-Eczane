using System;
using System.Data;
using System.Drawing;
using System.IO;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmSettings : Form
    {
        private string LogoYolu = "";

        public FrmSettings()
        {
            InitializeComponent();
            AyarlariYukle();
        }

        private void AyarlariYukle()
        {
            try
            {
                using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
                {
                    baglanti.Open();

                    
                    string eczaneSorgu = @"
                        SELECT TOP 1 *
                        FROM EczaneBilgileri
                        ORDER BY EczaneID";

                    using (SqlCommand komut = new SqlCommand(eczaneSorgu, baglanti))
                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            txtPharmacyName.Text = okuyucu["EczaneAdi"].ToString();
                            txtPharmacistName.Text = okuyucu["EczaciAdi"].ToString();
                            txtPharmacyPhone.Text = okuyucu["Telefon"].ToString();
                            txtPharmacyEmail.Text = okuyucu["Eposta"].ToString();
                            txtPharmacyAddress.Text = okuyucu["Adres"].ToString();

                            LogoYolu = okuyucu["LogoYolu"].ToString();

                            if (!string.IsNullOrEmpty(LogoYolu) && File.Exists(LogoYolu))
                            {
                                if (picPharmacyLogo.Image != null)
                                {
                                    picPharmacyLogo.Image.Dispose();
                                }

                                picPharmacyLogo.Image = Image.FromFile(LogoYolu);
                            }
                        }
                    }

                    
                    string kullaniciSorgu = @"
                        SELECT TOP 1 KullaniciAdi, KullaniciRolu
                        FROM Kullanicilar
                        WHERE AktifMi = 1
                        ORDER BY KullaniciID";

                    using (SqlCommand komut = new SqlCommand(kullaniciSorgu, baglanti))
                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            txtUserName.Text = okuyucu["KullaniciAdi"].ToString();
                            txtUserRole.Text = okuyucu["KullaniciRolu"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ayarlar yüklenirken hata oluştu: " + ex.Message,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPharmacyName.Text))
            {
                MessageBox.Show(
                    "Eczane adı boş bırakılamaz.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        IF EXISTS (SELECT 1 FROM EczaneBilgileri)
                        BEGIN
                            UPDATE EczaneBilgileri
                            SET EczaneAdi = @EczaneAdi,
                                EczaciAdi = @EczaciAdi,
                                Telefon = @Telefon,
                                Eposta = @Eposta,
                                Adres = @Adres,
                                LogoYolu = @LogoYolu
                        END
                        ELSE
                        BEGIN
                            INSERT INTO EczaneBilgileri
                            (
                                EczaneAdi,
                                EczaciAdi,
                                Telefon,
                                Eposta,
                                Adres,
                                LogoYolu,
                                KayitTarihi
                            )
                            VALUES
                            (
                                @EczaneAdi,
                                @EczaciAdi,
                                @Telefon,
                                @Eposta,
                                @Adres,
                                @LogoYolu,
                                GETDATE()
                            )
                        END";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.Add("@EczaneAdi", SqlDbType.NVarChar).Value =
                            txtPharmacyName.Text.Trim();

                        komut.Parameters.Add("@EczaciAdi", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtPharmacistName.Text)
                            ? (object)DBNull.Value
                            : txtPharmacistName.Text.Trim();

                        komut.Parameters.Add("@Telefon", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtPharmacyPhone.Text)
                            ? (object)DBNull.Value
                            : txtPharmacyPhone.Text.Trim();

                        komut.Parameters.Add("@Eposta", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtPharmacyEmail.Text)
                            ? (object)DBNull.Value
                            : txtPharmacyEmail.Text.Trim();

                        komut.Parameters.Add("@Adres", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtPharmacyAddress.Text)
                            ? (object)DBNull.Value
                            : txtPharmacyAddress.Text.Trim();

                        komut.Parameters.Add("@LogoYolu", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(LogoYolu)
                            ? (object)DBNull.Value
                            : LogoYolu;

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Eczane bilgileri başarıyla kaydedildi.",
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ayarlar kaydedilemedi: " + ex.Message,
                    "A ECZA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSelectLogo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dosyaSec = new OpenFileDialog())
            {
                dosyaSec.Title = "Eczane Logosu Seç";
                dosyaSec.Filter =
                    "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

                if (dosyaSec.ShowDialog() == DialogResult.OK)
                {
                    LogoYolu = dosyaSec.FileName;

                    if (picPharmacyLogo.Image != null)
                    {
                        picPharmacyLogo.Image.Dispose();
                        picPharmacyLogo.Image = null;
                    }

                    using (FileStream dosya = new FileStream(LogoYolu, FileMode.Open, FileAccess.Read))
                    {
                        picPharmacyLogo.Image = Image.FromStream(dosya);
                    }
                }
            }
        }
    }
}