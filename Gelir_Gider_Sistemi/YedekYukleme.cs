using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Gelir_Gider_Sistemi
{
    public partial class YedekYukleme : Form
    {
        public YedekYukleme()
        {
            InitializeComponent();
        }

        private void BtnKapat_Click(object sender, EventArgs e)
        {
            this.Close();           
        }

        private void BtnYukle_Click(object sender, EventArgs e)
        {
            string dosyaYolu = TxtDosyaYolu.Text.Trim();

            if (string.IsNullOrEmpty(dosyaYolu))
            {
                MessageBox.Show("Lütfen bir dosya seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!File.Exists(dosyaYolu))
            {
                MessageBox.Show("Seçilen dosya bulunamadı! Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                              
            try
            {

                string dosyaUzantisi = Path.GetExtension(dosyaYolu).ToLower();

                if (dosyaUzantisi == ".bak")
                {
                    YedekDosyayiYukle(dosyaYolu);
                }
                else if (dosyaUzantisi == ".xls" || dosyaUzantisi == ".xlsx")
                {
                    ExcelDosyasiniIsle(dosyaYolu);
                }
                else
                {
                    MessageBox.Show("Desteklenmeyen dosya türü!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yükleme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void YedekDosyayiYukle(string dosyaYolu)
        {
            MessageBox.Show("Yedek dosyası başarıyla yüklendi: " + dosyaYolu, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExcelDosyasiniIsle(string dosyaYolu)
        {
            MessageBox.Show("Excel dosyası işlendi: " + dosyaYolu, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Yedek Dosyanızı Seçin",
                Filter = "Yedek Dosyaları (*.bak;*.xls;*.xlsx)|*.bak;*.xls;*.xlsx|Tüm Dosyalar (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                TxtDosyaYolu.Text = openFileDialog.FileName;
            }
        }
    }
}
