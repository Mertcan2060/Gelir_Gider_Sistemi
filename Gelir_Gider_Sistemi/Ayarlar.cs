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
    public partial class Ayarlar : Form
    {
        public Ayarlar()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
        private void BtnYedektenGeriyukle_Click(object sender, EventArgs e)
        {
            YedekYukleme yedekYukleme = new YedekYukleme(); 
            yedekYukleme.Show();    
        }

        private void BtnGelirEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TxtGelirTipi.Text))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO GelirTipleri (GelirAdi) VALUES (@GelirAdi)", baglanti);
                komut.Parameters.AddWithValue("@GelirAdi", TxtGelirTipi.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();

                ListBGelir.Items.Add(TxtGelirTipi.Text);
                TxtGelirTipi.Clear();
            }
            else
            {
                MessageBox.Show("Lütfen bir gelir tipi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGiderEkle_Click(object sender, EventArgs e)
        {
            {
                if (!string.IsNullOrWhiteSpace(TxtGiderTipi.Text))
                {
                    ListBGider.Items.Add(TxtGiderTipi.Text);
                    TxtGiderTipi.Clear();
                }
                else
                {
                    MessageBox.Show("Lütfen bir gider tipi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnÖdemeTipiEkle_Click(object sender, EventArgs e)
        {
            {
                if (!string.IsNullOrWhiteSpace(TxtOdemeTipi.Text))
                {
                    ListBOdemeTipi.Items.Add(TxtOdemeTipi.Text);
                    TxtOdemeTipi.Clear();
                }
                else
                {
                    MessageBox.Show("Lütfen bir ödeme tipi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnGelirSil_Click(object sender, EventArgs e)
        {
            if (ListBGelir.SelectedItem != null) 
            {
                ListBGelir.Items.Remove(ListBGelir.SelectedItem);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGiderSil_Click(object sender, EventArgs e)
        {
            if (ListBGider.SelectedItem != null)
            {
                ListBGider.Items.Remove(ListBGider.SelectedItem);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnÖdemeTipiSil_Click(object sender, EventArgs e)
        {
            if (ListBOdemeTipi.SelectedItem != null)
            {
                ListBOdemeTipi.Items.Remove(ListBOdemeTipi.SelectedItem);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBolgeEkle_Click(object sender, EventArgs e)
        {
            {
                if (!string.IsNullOrWhiteSpace(TxtBolgeAdi.Text))
                {
                    ListBBolge.Items.Add(TxtBolgeAdi.Text);
                    TxtBolgeAdi.Clear();
                }
                else
                {
                    MessageBox.Show("Lütfen bir bölge adı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnSatisTemsilciEkle_Click(object sender, EventArgs e)
        {
            {
                if (!string.IsNullOrWhiteSpace(TxtSatisTemsilcisi.Text))
                {
                    ListBSatisTemsilcileri.Items.Add(TxtSatisTemsilcisi.Text);
                    TxtSatisTemsilcisi.Clear();
                }
                else
                {
                    MessageBox.Show("Lütfen bir satiş temsilcisi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnEkAlanEkle_Click(object sender, EventArgs e)
        {
            {
                if (!string.IsNullOrWhiteSpace(TxtEkAlan.Text))
                {
                    ListBEkAlanlar.Items.Add(TxtEkAlan.Text);
                    TxtEkAlan.Clear();
                }
                else
                {
                    MessageBox.Show("Lütfen bir gider tipi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnBolgeSil_Click(object sender, EventArgs e)
        {
            if (ListBBolge.SelectedItem != null)
            {
                ListBBolge.Items.Remove(ListBBolge.SelectedItem);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTemsilciSil_Click(object sender, EventArgs e)
        {
            if (ListBSatisTemsilcileri.SelectedItem != null)
            {
                ListBSatisTemsilcileri.Items.Remove(ListBSatisTemsilcileri.SelectedItem);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEkAlanSil_Click(object sender, EventArgs e)
        {
            if (ListBEkAlanlar.SelectedItem != null)
            {
                ListBEkAlanlar.Items.Remove(ListBEkAlanlar.SelectedItem);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand kontrolKomut = new SqlCommand("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi OR Eposta = @Eposta", baglanti);
            kontrolKomut.Parameters.AddWithValue("@KullaniciAdi", TxtKullaniciAdi.Text);
            kontrolKomut.Parameters.AddWithValue("@Eposta", TxtEposta.Text);

            int kayitSayisi = (int)kontrolKomut.ExecuteScalar();

            if (kayitSayisi > 0)
            {
                MessageBox.Show("Bu Kullanıcı Adı veya E-posta zaten kayıtlı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {

                SqlCommand komut = new SqlCommand("INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Eposta, SifreHash, Sifre) values (@P1, @P2, @P3, @P4, @P5)", baglanti);
                komut.Parameters.AddWithValue("@P1", txtAdSoyad.Text);
                komut.Parameters.AddWithValue("@P2", TxtKullaniciAdi.Text);
                komut.Parameters.AddWithValue("@P3", TxtEposta.Text);
                komut.Parameters.AddWithValue("@P4", TxtSifreTekrar.Text);
                komut.Parameters.AddWithValue("@P5", TxtSifre.Text);
                komut.ExecuteNonQuery();
                txtAdSoyad.Clear();
                TxtKullaniciAdi.Clear();
                TxtEposta.Clear();  
                TxtSifreTekrar.Clear();
                TxtSifre.Clear();   
                MessageBox.Show("Kullanıcı başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            baglanti.Close();
        }

        private void BtnKapat_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void BtnYedekAl_Click(object sender, EventArgs e)
        {
            try
            {
                string yedekYolu = @"C:\yedek\GelirGiderDB.bak";
                string sqlKomut = $"BACKUP DATABASE [Gelir-Gider_Sistemi] TO DISK = '{yedekYolu}'";

                baglanti.Open();
                SqlCommand komut = new SqlCommand(sqlKomut, baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Veritabanı yedeği başarıyla alındı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yedek alma sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGelirVeGiderTabloSıfırla_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Gelir-Gider tablosunu sıfırlamak istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("DELETE FROM GelirGider; DBCC CHECKIDENT ('GelirGider', RESEED, 0);", baglanti);
                    komut.ExecuteNonQuery();
                    baglanti.Close();

                    MessageBox.Show("Gelir-Gider tablosu başarıyla sıfırlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Tablo sıfırlama sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnTahsilatVeOdemeTablosuSıfırla_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Tahsilat-Ödeme tablosunu sıfırlamak istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand("DELETE FROM TahsilatOdeme; DBCC CHECKIDENT ('TahsilatOdeme', RESEED, 0);", baglanti);
                    komut.ExecuteNonQuery();
                    baglanti.Close();

                    MessageBox.Show("Tahsilat-Ödeme tablosu başarıyla sıfırlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Tablo sıfırlama sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ChkSifreDegistir_CheckedChanged(object sender, EventArgs e)
        {
            bool sifreAlanlariGoster = ChkSifreDegistir.Checked;

            TxtSifre.Visible = sifreAlanlariGoster;
            TxtSifreTekrar.Visible = sifreAlanlariGoster;
            LblSifre.Visible = sifreAlanlariGoster;
            LblSifreTekrar.Visible = sifreAlanlariGoster;
        }

        private void TpKullaniciİslemleri_Click(object sender, EventArgs e)
        {
            TxtSifre.PasswordChar = '*';
            TxtSifreTekrar.PasswordChar = '*';
            TxtSifre.Visible = false;
            TxtSifreTekrar.Visible = false;
            LblSifre.Visible = false;
            LblSifreTekrar.Visible = false;
            ChkSifreDegistir.Checked = false;
        }

        private void VerileriYukle()
        {
            try
            {
                baglanti.Open();

                SqlCommand gelirKomut = new SqlCommand("SELECT GelirTipi FROM Listeler", baglanti);
                SqlDataReader gelirReader = gelirKomut.ExecuteReader();
                while (gelirReader.Read())
                {
                    ListBGelir.Items.Add(gelirReader["GelirTipi"].ToString());
                }
                gelirReader.Close();

                SqlCommand giderKomut = new SqlCommand("SELECT GiderTipi FROM Listeler", baglanti);
                SqlDataReader giderReader = giderKomut.ExecuteReader();
                while (giderReader.Read())
                {
                    ListBGider.Items.Add(giderReader["GiderTipi"].ToString());
                }
                giderReader.Close();

                SqlCommand odemeKomut = new SqlCommand("SELECT OdemeTipi FROM Listeler", baglanti);
                SqlDataReader odemeReader = odemeKomut.ExecuteReader();
                while (odemeReader.Read())
                {
                    ListBOdemeTipi.Items.Add(odemeReader["OdemeTipi"].ToString());
                }
                odemeReader.Close();

                SqlCommand bolgeKomut = new SqlCommand("SELECT BolgeAdi FROM RaporAlanlari", baglanti);
                SqlDataReader bolgeReader = bolgeKomut.ExecuteReader();
                while (bolgeReader.Read())
                {
                    ListBBolge.Items.Add(bolgeReader["BolgeAdi"].ToString());
                }
                bolgeReader.Close();

                SqlCommand temsilciKomut = new SqlCommand("SELECT SatisTemsilcisi FROM RaporAlanlari", baglanti);
                SqlDataReader temsilciReader = temsilciKomut.ExecuteReader();
                while (temsilciReader.Read())
                {
                    ListBSatisTemsilcileri.Items.Add(temsilciReader["SatisTemsilcisi"].ToString());
                }
                temsilciReader.Close();

                SqlCommand ekAlanKomut = new SqlCommand("SELECT EkAlan FROM RaporAlanlari", baglanti);
                SqlDataReader ekAlanReader = ekAlanKomut.ExecuteReader();
                while (ekAlanReader.Read())
                {
                    ListBEkAlanlar.Items.Add(ekAlanReader["EkAlan"].ToString());
                }
                ekAlanReader.Close();

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                baglanti.Close();
            }
        }

        private void TpListeler_Click(object sender, EventArgs e)
        {
            VerileriYukle();
            GlobalData.VerileriYukle(baglanti);
        }

        private void TpRaporAlanları_Click(object sender, EventArgs e)
        {
            VerileriYukle();
            GlobalData.VerileriYukle(baglanti);
        }

        public static class GlobalData
        {
            public static List<string> GelirTipi = new List<string>();
            public static List<string> GiderTipi = new List<string>();
            public static List<string> OdemeTipi = new List<string>();
            public static List<string> BolgeAdi = new List<string>();
            public static List<string> SatisTemsilcisi = new List<string>();
            public static List<string> EkAlan = new List<string>();

            public static void VerileriYukle(SqlConnection baglanti)
            {
                try
                {
                    GelirTipi.Clear();
                    GiderTipi.Clear();
                    OdemeTipi.Clear();
                    BolgeAdi.Clear();
                    SatisTemsilcisi.Clear();
                    EkAlan.Clear();

                    baglanti.Open();

                    SqlCommand komut = new SqlCommand("SELECT * FROM Listeler", baglanti);
                    SqlDataReader reader = komut.ExecuteReader();

                    while (reader.Read())
                    {
                        if (reader["GelirTipi"] != DBNull.Value)
                            GelirTipi.Add(reader["GelirTipi"].ToString());

                        if (reader["GiderTipi"] != DBNull.Value)
                            GiderTipi.Add(reader["GiderTipi"].ToString());

                        if (reader["OdemeTipi"] != DBNull.Value)
                            OdemeTipi.Add(reader["OdemeTipi"].ToString());

                        if (reader["BolgeAdi"] != DBNull.Value)
                            BolgeAdi.Add(reader["BolgeAdi"].ToString());

                        if (reader["SatisTemsilcisi"] != DBNull.Value)
                            SatisTemsilcisi.Add(reader["SatisTemsilcisi"].ToString());

                        if (reader["EkAlan"] != DBNull.Value)
                            EkAlan.Add(reader["EkAlan"].ToString());
                    }

                    reader.Close();
                    baglanti.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (baglanti.State == ConnectionState.Open)
                        baglanti.Close();
                }
            }
        }

        private void Ayarlar_Load(object sender, EventArgs e)
        {
            VerileriYukle();
            GlobalData.VerileriYukle(baglanti);

            TxtSifre.PasswordChar = '*';
            TxtSifreTekrar.PasswordChar = '*';

            TxtSifre.Visible = false;
            TxtSifreTekrar.Visible = false;
            LblSifre.Visible = false;
            LblSifreTekrar.Visible = false;

            ChkSifreDegistir.Checked = false;
        }
    }
}