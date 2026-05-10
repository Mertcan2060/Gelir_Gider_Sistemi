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

namespace Gelir_Gider_Sistemi
{
    public partial class gelirgiderform : Form
    {
        public gelirgiderform()
        {
            InitializeComponent();
        }

        private void cARİEKLEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CariTanimEkrani cariTanim = new CariTanimEkrani();
            cariTanim.ShowDialog(); 
        }

        private void cariListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CariTanimEkrani cariTanim = new CariTanimEkrani();
            cariTanim.ShowDialog();
        }

        private void devirBakiyeGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CariDevirDegistirme cariDevir = new CariDevirDegistirme();
            cariDevir.ShowDialog(); 
        }

        private void cToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CariOzetDurum cariOzet = new CariOzetDurum();   
            cariOzet.ShowDialog();  
        }

        private void cariDetayRaporuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CariDetayRapor cariDetay = new CariDetayRapor();
            cariDetay.ShowDialog(); 
        }

        private void gelirGiderGirişiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GelirGiderGirisi gelirGiderGirisi = new GelirGiderGirisi();   
            gelirGiderGirisi.ShowDialog();    
        }

        private void gelirGiderListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GelirGidrListesi gelirGidrListesi = new GelirGidrListesi();
            gelirGidrListesi.ShowDialog();      
        }

        private void tahsilatÖdemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TahsilatOdemeFormu tahsilatOdemeFormu = new TahsilatOdemeFormu();
            tahsilatOdemeFormu.ShowDialog();    
        }

        private void tahsilatÖdemeListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TahsilatlarOdemeler tahsilatlarOdemeler = new TahsilatlarOdemeler();
            tahsilatlarOdemeler.ShowDialog();   
        }

        private void ayarlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ayarlar ayarlar = new Ayarlar();    
            ayarlar.ShowDialog();   
        }

        private void programıKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gelirgiderform_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            using (SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False"))
            {
                baglanti.Open();

                SqlCommand cmdGelir = new SqlCommand("SELECT ISNULL(SUM(Tutar), 0) FROM TahsilatOdeme WHERE IslemTipi = 'Gelir'", baglanti);
                SqlCommand cmdGider = new SqlCommand("SELECT ISNULL(SUM(Tutar), 0) FROM TahsilatOdeme WHERE IslemTipi = 'Gider'", baglanti);
                SqlCommand cmdTahsilat = new SqlCommand("SELECT ISNULL(SUM(Tutar), 0) FROM TahsilatOdeme WHERE IslemTipi = 'Tahsilat'", baglanti);
                SqlCommand cmdOdeme = new SqlCommand("SELECT ISNULL(SUM(Tutar), 0) FROM TahsilatOdeme WHERE IslemTipi = 'Ödeme'", baglanti);

            }
        }
    }
}
