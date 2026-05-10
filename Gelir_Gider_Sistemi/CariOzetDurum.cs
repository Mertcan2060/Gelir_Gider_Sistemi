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
        public partial class CariOzetDurum : Form
        {
            public CariOzetDurum()
            {
                InitializeComponent();
            }
            public string SecilenCariDurumu { get; private set; }
            public int SecilenDevirBakiyesi { get; private set; }
            public string SecilenAlacakDurumumuz { get; private set; }  
            public int SecilenBorcDurumumuz { get; private set; }   
            public int SecilenBakiye {  get; private set; } 
            public string SecilenDurum {  get; private set; }       

            SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
            private void kapatToolStripMenuItem_Click(object sender, EventArgs e)
            {
                this.Close();
            }

            private void raporAlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SecilenCariDurumu))
            {
                MessageBox.Show("Lütfen önce bir cari satırına çift tıklayarak seçim yapınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenCari = SecilenCariDurumu;
            DateTime baslangicTarihi = new DateTime(2000, 1, 1);
            DateTime bitisTarihi = DateTime.Today;
            string raporAlani = "Hepsi";
            string raporDetayi = "Hepsi";
            bool detayGosterilsinMi = false;

            RaporlamaSayfası raporForm = new RaporlamaSayfası(secilenCari, baslangicTarihi, bitisTarihi, raporAlani, raporDetayi, detayGosterilsinMi);
            raporForm.ShowDialog();
        }

        private void BtnFiltrele_Click(object sender, EventArgs e)
        {
            string secilenCari = ComboCariDurumu.SelectedItem.ToString();

            string query = "SELECT * FROM CariOzetDurum";

            if (secilenCari != "Tümü")
            {
                query += " WHERE CariDurumu = @CariDurumu";
            }

            try
            {
                SqlDataAdapter da = new SqlDataAdapter(query, baglanti);
                if (secilenCari != "Tümü")
                {
                    da.SelectCommand.Parameters.AddWithValue("@CariDurumu", secilenCari);
                }

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filtreleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void CariOzetDurum_Load(object sender, EventArgs e)
            {
                GlobalData.VerileriYukle(baglanti);
                CariDurumlariniYukle();
            }

        private void CariDurumlariniYukle()
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT DISTINCT CariDurumu FROM CariOzetDurum", baglanti);
                SqlDataReader reader = komut.ExecuteReader();

                ComboCariDurumu.Items.Clear();
                ComboCariDurumu.Items.Add("Tümü");

                while (reader.Read())
                {
                    ComboCariDurumu.Items.Add(reader["CariDurumu"].ToString());
                }

                ComboCariDurumu.SelectedIndex = 0;  
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    SecilenCariDurumu = dataGridView1.Rows[e.RowIndex].Cells["CariDurumu"].Value.ToString();
                    SecilenDevirBakiyesi = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["DevirBakiyesi"].Value.ToString());
                    SecilenAlacakDurumumuz = dataGridView1.Rows[e.RowIndex].Cells["AlacakDurumumuz"].Value.ToString();
                    SecilenBorcDurumumuz = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["BorcDurumumuz"].Value.ToString());
                    SecilenBakiye = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["Bakiye"].Value.ToString());
                    SecilenDurum = dataGridView1.Rows[e.RowIndex].Cells["Durum"].Value.ToString();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
