using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Gelir_Gider_Sistemi.Ayarlar;

namespace Gelir_Gider_Sistemi
{
    public partial class CariDevirDegistirme : Form
    {
        public CariDevirDegistirme()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
        private void BtnCariArama_Click(object sender, EventArgs e)
        {
            CariAramaEkranı cariArama = new CariAramaEkranı();
            if (cariArama.ShowDialog() == DialogResult.OK)
            {
                TxtCariUnvani.Text = cariArama.SecilenCariUnvan;
            }
        }

        private void kapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void devirGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO CariDevir(CariUnvani, DevirBakiyesi, Alacak, Borc, Bakiye, Durum) values(@P1, @P2, @P3, @P4, @P5, @P6) where ID=@ID");
                komut.Parameters.AddWithValue("@P1", TxtCariUnvani.Text);
                komut.Parameters.AddWithValue("@P2", TxtDevirBakiyesi.Text);
                komut.Parameters.AddWithValue("@P3", TxtAlacakDurumumuz.Text);
                komut.Parameters.AddWithValue("@P4", TxtBorcDurumumuz.Text);
                komut.Parameters.AddWithValue("@P5", TxtBakiye.Text);
                komut.Parameters.AddWithValue("@P6", TxtDurum.Text);
                komut.ExecuteNonQuery();
                MessageBox.Show("Başarıyla Güncellendi!");
                TxtCariUnvani.Clear();
                TxtDevirBakiyesi.Clear();
                TxtAlacakDurumumuz.Clear();
                TxtBorcDurumumuz.Clear();
                TxtBakiye.Clear();
                TxtDurum.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt eklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }
        
        private void cariSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CariAramaEkranı cariArama = new CariAramaEkranı();
            cariArama.ShowDialog(); 
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO CariDevir(CariUnvani, DevirBakiyesi, Alacak, Borc, Bakiye, Durum) VALUES (@P1, @P2, @P3, @P4, @P5, @P6)", baglanti);
                komut.Parameters.AddWithValue("@P1", TxtCariUnvani.Text);
                komut.Parameters.AddWithValue("@P2", TxtDevirBakiyesi.Text);
                komut.Parameters.AddWithValue("@P3", TxtAlacakDurumumuz.Text);
                komut.Parameters.AddWithValue("@P4", TxtBorcDurumumuz.Text);
                komut.Parameters.AddWithValue("@P5", TxtBakiye.Text);
                komut.Parameters.AddWithValue("@P6", TxtDurum.Text);

                komut.ExecuteNonQuery();

                MessageBox.Show("Kayıt başarıyla güncellendi.");

                TxtCariUnvani.Clear();
                TxtDevirBakiyesi.Clear();
                TxtAlacakDurumumuz.Clear();
                TxtBorcDurumumuz.Clear();
                TxtBakiye.Clear();
                TxtDurum.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt eklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void BtnKapat_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void CariDevirDegistirme_Load(object sender, EventArgs e)
        {
            GlobalData.VerileriYukle(baglanti);
        }

        private void RBAlacak_CheckedChanged(object sender, EventArgs e)
        {
            if (RBAlacak.Checked)
            {
                TxtDurum.Text = "Alacak";
                TxtAlacakDurumumuz.Text = TxtDevirBakiyesi.Text;
                TxtBorcDurumumuz.Text = "0";
            }
        }

        private void RBBorc_CheckedChanged(object sender, EventArgs e)
        {
            if (RBBorc.Checked)
            {
                TxtDurum.Text = "Borç";
                TxtBorcDurumumuz.Text = TxtDevirBakiyesi.Text;
                TxtAlacakDurumumuz.Text = "0";
            }
        }
    }
}
