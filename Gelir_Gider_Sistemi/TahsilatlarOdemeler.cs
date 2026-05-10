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
    public partial class TahsilatlarOdemeler : Form
    {
        public TahsilatlarOdemeler()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");

        public string SecilenBaslangicTarih {  get; private set; }
        public string SecilenIslemTipi { get; private set; }
        public int SecilenToplamTahsilat { get; private set; }
        public int SecilenToplamOdeme { get; private set; }

        private void formUKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void tahsilatÖdemeSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (TahsilatOdemeFormu tahsilatOdemeFormu = new TahsilatOdemeFormu())
            {
                if (tahsilatOdemeFormu.ShowDialog() == DialogResult.OK)
                {
                    GlobalData.VerileriYukle(baglanti);
                }
            }
        }

        private void raporAlToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DateTime baslangic = new DateTime(2000, 1, 1); 
            DateTime bitis = DateTime.Now.AddDays(1);      

            string cari = "";
            string alan = "Hepsi";   
            string detay = "Hepsi";
            bool detayGosterilsin = true;

            RaporlamaSayfası rapor = new RaporlamaSayfası(cari, baslangic, bitis, alan, detay, detayGosterilsin);
            rapor.ShowDialog();
        }

        private void TahsilatlarOdemeler_Load(object sender, EventArgs e)
        {
            ComboIslemTipi.Items.Add("Gelir");
            ComboIslemTipi.Items.Add("Gider");
            GlobalData.VerileriYukle(baglanti);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex>= 0) 
            {
                SecilenBaslangicTarih = dataGridView1.Rows[e.RowIndex].Cells["BelgeTarih"].Value.ToString();
                SecilenIslemTipi = dataGridView1.Rows[e.RowIndex].Cells["IslemTipi"].Value.ToString();
                SecilenToplamTahsilat = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["Tutar"].Value.ToString());
                SecilenToplamOdeme = int.Parse(dataGridView1.Rows[e.RowIndex].Cells["ToplamTutar"].Value.ToString());
            }
        }
    }
}
