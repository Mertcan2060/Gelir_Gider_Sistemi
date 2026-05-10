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
    public partial class girisform : Form
    {
        public girisform()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
        private void btncikis_Click(object sender, EventArgs e)
        {
            this .Close();  
        }

        private void btngiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = TxtKullaniciAdı.Text;
            string sifre = TxtSifre.Text;

            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi=@kullaniciAdi AND Sifre=@sifre", baglanti);
            komut.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
            komut.Parameters.AddWithValue("@sifre", sifre);

            int sonuc = (int)komut.ExecuteScalar();
            baglanti.Close();

            if (sonuc > 0)
            {
                gelirgiderform gelirgider = new gelirgiderform();
                gelirgider.ShowDialog();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void girisform_Load(object sender, EventArgs e)
        {
            TxtSifre.PasswordChar = '*';
            TxtKullaniciAdı.Text = "merto";
            TxtSifre.Text = "123";
        }
    }
}
