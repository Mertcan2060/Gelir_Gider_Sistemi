using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class TahsilatOdemeFormu : Form
    {
        public TahsilatOdemeFormu()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
        private void BtnCariArama_Click(object sender, EventArgs e)
        {
            using (CariAramaEkranı cariArama = new CariAramaEkranı())
            {
                if (cariArama.ShowDialog() == DialogResult.OK)
                {
                    TxtCariUnvani.Text = cariArama.SecilenCariUnvan;
                    BilgileriGetir(cariArama.SecilenCariUnvan);
                }
            }
        }

        private void TahsilatOdemeFormu_Load(object sender, EventArgs e)
        {                   
            ComboIslemTipi.Items.Add("Tahsilat");
            ComboIslemTipi.Items.Add("Ödeme");
            GlobalData.VerileriYukle(baglanti);
        }

        private void BtnEkleGuncelle_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(TxtCariUnvani.Text) ||
                string.IsNullOrWhiteSpace(ComboIslemTipi.Text) ||
                string.IsNullOrWhiteSpace(TxtTutarTL.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            if (!decimal.TryParse(TxtTutarTL.Text, out decimal tutar))
            {
                MessageBox.Show("Lütfen geçerli bir tutar girin (örn. 1000.50).");
                return;
            }

            using (SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False"))
            {
                baglanti.Open();

                string query = @"
            MERGE INTO TahsilatOdeme AS target
            USING (SELECT @CariUnvani AS CariUnvani) AS source
            ON target.CariUnvani = source.CariUnvani
            WHEN MATCHED THEN 
                UPDATE SET 
                    BelgeTarih = @P1,
                    IslemTipi = @P2,
                    Tutar = @P3,
                    Aciklama = @P4
            WHEN NOT MATCHED THEN 
                INSERT (BelgeTarih, IslemTipi, Tutar, Aciklama, CariUnvani)
                VALUES (@P1, @P2, @P3, @P4, @CariUnvani);";

                using (SqlCommand komut = new SqlCommand(query, baglanti))
                {
                    komut.Parameters.AddWithValue("@P1", DTBelgeIslemTarihi.Value);
                    komut.Parameters.AddWithValue("@P2", ComboIslemTipi.SelectedItem?.ToString() ?? "");
                    komut.Parameters.AddWithValue("@P3", tutar);
                    komut.Parameters.AddWithValue("@P4", TxtTahsilatOdemeAciklama.Text);
                    komut.Parameters.AddWithValue("@CariUnvani", TxtCariUnvani.Text);

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Başarıyla Eklendi / Güncellendi.");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                string query = "DELETE FROM TahsilatOdeme WHERE CariUnvani = @CariUnvani";

                using (SqlCommand komut = new SqlCommand(query, baglanti))
                {
                    komut.Parameters.AddWithValue("@CariUnvani", TxtCariUnvani.Text);
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Başarıyla Silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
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

        private void TxtCariUnvani_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TxtCariUnvani.Text))
            {
                BilgileriGetir(TxtCariUnvani.Text.Trim());
            }
        }

        private void BilgileriGetir(string cariUnvani)
        {
            if (string.IsNullOrEmpty(cariUnvani))
                return;

            try
            {
                using (SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False"))
                {
                    baglanti.Open();
                    string query = "SELECT TOP 1 * FROM TahsilatOdeme WHERE CariUnvani = @CariUnvani ORDER BY BelgeTarih DESC";

                    using (SqlCommand komut = new SqlCommand(query, baglanti))
                    {
                        komut.Parameters.AddWithValue("@CariUnvani", cariUnvani);

                        using (SqlDataReader reader = komut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                MessageBox.Show("Veri bulundu!"); 

                                DTBelgeIslemTarihi.Value = Convert.ToDateTime(reader["BelgeTarih"]);
                                TxtTutarTL.Text = reader["Tutar"].ToString();
                                TxtTahsilatOdemeAciklama.Text = reader["Aciklama"].ToString();

                                string islemTipi = reader["IslemTipi"].ToString();
                                if (ComboIslemTipi.Items.Contains(islemTipi))
                                {
                                    ComboIslemTipi.SelectedItem = islemTipi;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Bu cari için kayıt bulunamadı.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
