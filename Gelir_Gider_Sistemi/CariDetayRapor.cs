using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Gelir_Gider_Sistemi.Ayarlar;

namespace Gelir_Gider_Sistemi
{
    public partial class CariDetayRapor : Form
    {
        public CariDetayRapor()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
        private void BtnCariArama_Click(object sender, EventArgs e)
        {
            CariAramaEkranı cariArama = new CariAramaEkranı();
            if (cariArama.ShowDialog() == DialogResult.OK)
            {
                TxtCariSec.Text = cariArama.SecilenCariUnvan;
            }
        }

        private void BtnFiltre_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = baglanti;

                if (RBtnCariDetayaGoreRapor.Checked)
                {
                    query = "SELECT * FROM FinansHareketleri WHERE CariUnvan = @cariUnvan AND Tarih BETWEEN @baslangic AND @bitis";
                    cmd.Parameters.AddWithValue("@cariUnvan", TxtCariSec.Text.Trim());
                }
                else if (RBtnRaporAlanınaGoreRapor.Checked)
                {
                    query = "SELECT * FROM FinansHareketleri WHERE RaporAlani = @raporAlani AND Tarih BETWEEN @baslangic AND @bitis";
                    cmd.Parameters.AddWithValue("@raporAlani", ComboRaporAlanı.SelectedItem.ToString());
                }

                cmd.CommandText = query; 

                cmd.Parameters.AddWithValue("@baslangic", DTBaslangicTarihi.Value.Date);
                cmd.Parameters.AddWithValue("@bitis", DTBitisTarihi.Value.Date);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                SatirRenkleriniAyarla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filtreleme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRaporAl_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtCariSec.Text) ||
                    ComboRaporAlanı.SelectedItem == null ||
                    ComboRaporDetayları.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen tüm seçimleri yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string secilenCari = TxtCariSec.Text.Trim();
                DateTime baslangic = DTBaslangicTarihi.Value.Date;
                DateTime bitis = DTBitisTarihi.Value.Date;
                string raporAlani = ComboRaporAlanı.SelectedItem.ToString();
                string raporDetayi = ComboRaporDetayları.SelectedItem.ToString();
                bool detayGoster = RBtnCariDetayaGoreRapor.Checked;

                RaporlamaSayfası raporSayfasi = new RaporlamaSayfası(secilenCari, baslangic, bitis, raporAlani, raporDetayi, detayGoster);
                raporSayfasi.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor alınırken bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKapat_Click(object sender, EventArgs e)
        {
            this.Close();       
        }

        private void CariDetayRapor_Load(object sender, EventArgs e)
        {
            ComboRaporAlanı.Items.Add("Tümü");
            ComboRaporAlanı.Items.Add("Bölge");
            ComboRaporAlanı.Items.Add("Satış Temsilcisi");
            ComboRaporAlanı.Items.Add("Ek Alan");
            ComboRaporDetayları.Items.Add("E-Ticaret");
            ComboRaporDetayları.Items.Add("Web");
            ComboRaporDetayları.Items.Add("Kurumsal");
            ComboRaporDetayları.Items.Add("Bireysel");
            GlobalData.VerileriYukle(baglanti);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                string gelirler = row.Cells["Gelirler"].Value?.ToString() ?? "N/A";
                string giderler = row.Cells["Giderler"].Value?.ToString() ?? "N/A";
                string tahsilatlar = row.Cells["Tahsilatlar"].Value?.ToString() ?? "N/A";
                string odemeler = row.Cells["Odemeler"].Value?.ToString() ?? "N/A";
                string bakiye = row.Cells["Bakiye"].Value?.ToString() ?? "N/A";
                string durum = row.Cells["Durum"].Value?.ToString() ?? "N/A";

                MessageBox.Show($"Gelirler: {gelirler}\nGiderler: {giderler}\nTahsilatlar: {tahsilatlar}\nÖdemeler: {odemeler}\nBakiye: {bakiye}\nDurum: {durum}",
                    "Detaylar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void SatirRenkleriniAyarla()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["İşlem"].Value != null)
                {
                    string islemTuru = row.Cells["İşlem"].Value.ToString();

                    switch (islemTuru)
                    {
                        case "Gelir":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "Gider":
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                        case "Tahsilat":
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                            break;
                        case "Ödeme":
                            row.DefaultCellStyle.BackColor = Color.Orange;
                            break;
                        default:
                            row.DefaultCellStyle.BackColor = Color.White;
                            break;
                    }
                }
            }
        }

        private void RBtnCariDetayaGoreRapor_CheckedChanged(object sender, EventArgs e)
        {
            if (RBtnCariDetayaGoreRapor.Checked)
            {
                TxtCariSec.Enabled = true;
                BtnCariArama.Enabled = true;

                ComboRaporAlanı.Enabled = false; 
                ComboRaporDetayları.Enabled = false;
            }
        }

        private void RBtnRaporAlanınaGoreRapor_CheckedChanged(object sender, EventArgs e)
        {
            if (RBtnRaporAlanınaGoreRapor.Checked)
            {
                TxtCariSec.Enabled = false;
                BtnCariArama.Enabled = false;

                ComboRaporAlanı.Enabled = true;
                ComboRaporDetayları.Enabled = true;
            }
        }
    }
}
