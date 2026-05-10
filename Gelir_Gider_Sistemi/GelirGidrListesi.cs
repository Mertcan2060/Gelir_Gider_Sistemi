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
    public partial class GelirGidrListesi : Form
    {
        public GelirGidrListesi()
        {
            InitializeComponent();
        }
        public string SecilenBaslangicTarih { get; private set; }
        public string SecilenIslemTipi { get; private set; }
        public string SecilenCariUnvan { get; private set; }
        public int SecilenToplamGelir { get; private set;}        

        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
        private void formUKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void GelirGidrListesi_Load(object sender, EventArgs e)
        {
            GlobalData.VerileriYukle(baglanti);

            ComboIslemTipi.Items.Clear();
            ComboIslemTipi.Items.Add("Tümü");
            ComboIslemTipi.Items.Add("Gelir");
            ComboIslemTipi.Items.Add("Gider");

            ComboIslemTipi.SelectedIndexChanged += ComboIslemTipi_SelectedIndexChanged;
            dataGridView1.RowPrePaint += dataGridView1_RowPrePaint;

            ComboIslemTipi.SelectedIndex = 0;
            FiltreleVeToplamlariGuncelle();
        }

        private void gelirGiderSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string secilenTip = ComboIslemTipi.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(secilenTip))
            {
                MessageBox.Show("Lütfen işlem tipi seçiniz (Gelir/Gider)", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = $"IslemTipi = '{secilenTip}'";
            }
        }

        private void raporAlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DateTime baslangicTarihi = dateTimePicker1.Value;
            DateTime bitisTarihi = dateTimePicker2.Value;
            string cariUnvan = TxtCariUnvani.Text; 
            string alan = ComboIslemTipi.SelectedItem?.ToString() ?? "Hepsi";
            string detay = "Hepsi";

            bool detayGosterilsinMi = true;

            var raporSayfa = new RaporlamaSayfası(cariUnvan, baslangicTarihi, bitisTarihi, alan, detay, detayGosterilsinMi);
            raporSayfa.ShowDialog();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SecilenBaslangicTarih = dataGridView1.Rows[e.RowIndex].Cells["BelgeTarihi"].Value.ToString();
                SecilenIslemTipi = dataGridView1.Rows[e.RowIndex].Cells["IslemTipi"].Value.ToString();
                SecilenCariUnvan = dataGridView1.Rows[e.RowIndex].Cells["CariUnvan"].Value.ToString();
                SecilenToplamGelir = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ToplamTutar"].Value.ToString()); 
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void ComboIslemTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilenTip = ComboIslemTipi.SelectedItem.ToString();
            if (dataGridView1.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = $"IslemTipi = '{secilenTip}'";
            }
            FiltreleVeToplamlariGuncelle();
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = dataGridView1.Rows[e.RowIndex];
            var islemTipi = row.Cells["IslemTipi"].Value?.ToString();

            if (islemTipi == "Gelir")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(198, 239, 206);
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
            else if (islemTipi == "Gider")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 199, 206);
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void FiltreleVeToplamlariGuncelle()
        {
            if (dataGridView1.DataSource is DataTable dt)
            {
                string filtre = "";
                string secilenTip = ComboIslemTipi.SelectedItem?.ToString();

                if (secilenTip == "Gelir")
                    filtre = "IslemTipi = 'Gelir'";
                else if (secilenTip == "Gider")
                    filtre = "IslemTipi = 'Gider'";

                dt.DefaultView.RowFilter = filtre;

                decimal toplamGelir = 0;
                decimal toplamGider = 0;

                foreach (DataRowView row in dt.DefaultView)
                {
                    string islemTipi = row["IslemTipi"].ToString();
                    decimal tutar = Convert.ToDecimal(row["ToplamTutar"]);

                    if (islemTipi == "Gelir")
                        toplamGelir += tutar;
                    else if (islemTipi == "Gider")
                        toplamGider += tutar;
                }

                TxtToplamGelir.Text = toplamGelir.ToString("N2");
                TxtToplamGider.Text = toplamGider.ToString("N2");
            }
        }
    }
}
