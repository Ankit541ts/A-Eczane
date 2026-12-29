using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Eczane_Yönetim_Uygulaması
{
    public partial class FrmDatabaseTest : Form
    {
        public FrmDatabaseTest()
        {
            InitializeComponent();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                using (var baglanti = VeritabaniBaglantisi.BaglantiOlustur())
                {
                    baglanti.Open();

                    MessageBox.Show(
                        "A ECZA veritabanına başarıyla bağlanıldı!",
                        "Bağlantı Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı bağlantısı kurulamadı!\n\nHata: " + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
