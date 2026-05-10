using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using static Gelir_Gider_Sistemi.Ayarlar;

namespace Gelir_Gider_Sistemi
{
    public partial class GelirGiderGirisi : Form
    {
        public GelirGiderGirisi()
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

        private void BtnEkleGuncelle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False"))
            {
                baglanti.Open();

                string query = @"
MERGE INTO GelirGider AS target
USING (SELECT @CariUnvan AS CariUnvan) AS source
ON target.CariUnvan = source.CariUnvan
WHEN MATCHED THEN 
    UPDATE SET 
        BelgeTarihi = @P1,
        IslemTipi = @P2,
        IslemTanimi = @P3,
        Aciklama = @P4,
        ParaBirimi = @P5,
        Kur = @P6,
        KdvHaricTutar = @P7,
        KdvTutar = @P8,
        ToplamTutar = @P9,
        TlTutar = @P10,
        OdemeSekli = @P11,
        OdemeAciklama = @P12,
        KdvOran = @P13
WHEN NOT MATCHED THEN 
    INSERT (BelgeTarihi, CariUnvan, IslemTipi, IslemTanimi, Aciklama, ParaBirimi, Kur, KdvHaricTutar, KdvTutar, ToplamTutar, TlTutar, OdemeSekli, OdemeAciklama, KdvOran)
    VALUES (@P1, @CariUnvan, @P2, @P3, @P4, @P5, @P6, @P7, @P8, @P9, @P10, @P11, @P12, @P13);";

                using (SqlCommand komut = new SqlCommand(query, baglanti))
                {
                    komut.Parameters.AddWithValue("@P1", DTBelgeİşlemTarihi.Value);
                    komut.Parameters.AddWithValue("@CariUnvan", TxtCariUnvani.Text.Trim());
                    komut.Parameters.AddWithValue("@P2", ComboIslemTipi.Text);
                    komut.Parameters.AddWithValue("@P3", ComboİslemTanımı.Text);
                    komut.Parameters.AddWithValue("@P4", TxtGelirGiderAciklama.Text);
                    komut.Parameters.AddWithValue("@P5", ComboParaBirimi.Text);
                    komut.Parameters.AddWithValue("@P6", decimal.TryParse(TxtKur.Text, out decimal kur) ? kur : 0);
                    komut.Parameters.AddWithValue("@P7", decimal.TryParse(TxtKdvHaricTutar.Text, out decimal kdvHaric) ? kdvHaric : 0);
                    komut.Parameters.AddWithValue("@P8", decimal.TryParse(TxtKdvTutariIslem.Text, out decimal kdvTutar) ? kdvTutar : 0);
                    komut.Parameters.AddWithValue("@P9", decimal.TryParse(TxtToplamTutarIslem.Text, out decimal toplamTutar) ? toplamTutar : 0);
                    komut.Parameters.AddWithValue("@P10", decimal.TryParse(TxtTutar.Text, out decimal tiTutar) ? tiTutar : 0);
                    komut.Parameters.AddWithValue("@P11", ComboOdemeSekli.Text);
                    komut.Parameters.AddWithValue("@P12", TxtOdemeAciklama.Text);
                    komut.Parameters.AddWithValue("@P13", decimal.TryParse(TxtKdvTutariTL.Text, out decimal kdvOran) ? kdvOran : 0);

                    komut.ExecuteNonQuery();

                    TxtCariUnvani.Clear();
                    ComboIslemTipi.SelectedIndex = -1;
                    ComboİslemTanımı.SelectedIndex = -1;
                    TxtGelirGiderAciklama.Clear();
                    ComboParaBirimi.SelectedIndex = -1;
                    TxtKur.Clear();
                    TxtKdvHaricTutar.Clear();
                    TxtKdvTutariIslem.Clear();
                    TxtToplamTutarIslem.Clear();
                    TxtTutar.Clear();
                    TxtKdvTutariTL.Clear();
                    ComboOdemeSekli.SelectedIndex = -1;
                    TxtOdemeAciklama.Clear();
                }

                MessageBox.Show("Kayıt Başarıyla Eklendi / Güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("DELETE FROM GelirGider WHERE BelgeTarihi = @P1 AND CariUnvan = @P2 AND IslemTipi = @P3 AND IslemTanimi = @P4", baglanti);
            komut.Parameters.AddWithValue("@P1", DTBelgeİşlemTarihi.Text);
            komut.Parameters.AddWithValue("@P2", TxtCariUnvani.Text);
            komut.Parameters.AddWithValue("@P3", ComboIslemTipi.Text);
            komut.Parameters.AddWithValue("@P4", ComboİslemTanımı.Text);
            komut.ExecuteNonQuery();
            TxtCariUnvani.Clear();
            ComboIslemTipi.Items.Clear();   
            ComboİslemTanımı.Items.Clear();     
            baglanti.Close();
        }

        private void BtnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GelirGiderGirisi_Load(object sender, EventArgs e)
        {
            ComboIslemTipi.Items.Add("Tümü");
            ComboIslemTipi.Items.Add("Gelir");
            ComboIslemTipi.Items.Add("Gider");

            ComboParaBirimi.Items.Add("TL");
            ComboParaBirimi.Items.Add("USD");
            ComboParaBirimi.Items.Add("EURO");

            ComboOdemeSekli.Items.Add("Cari");
            ComboOdemeSekli.Items.Add("Nakit");
            ComboOdemeSekli.Items.Add("Eft");
            ComboOdemeSekli.Items.Add("Havale");

            ComboIslemTipi.SelectedIndexChanged += ComboİslemTipi_SelectedIndexChanged;

            GlobalData.VerileriYukle(baglanti);
        }

        private void ComboİslemTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoldurIslemTanimi(ComboIslemTipi.Text);
        }

        private void DoldurIslemTanimi(string islemTipi)
        {
            ComboİslemTanımı.Items.Clear();

            if (islemTipi == "Gelir")
            {
                ComboİslemTanımı.Items.Add("Program Satışı");
                ComboİslemTanımı.Items.Add("Revizyon");
            }
            else if (islemTipi == "Gider")
            {
                ComboİslemTanımı.Items.Add("Komisyon");
                ComboİslemTanımı.Items.Add("Gıda");
                ComboİslemTanımı.Items.Add("Yol");
                ComboİslemTanımı.Items.Add("Fatura");
                ComboİslemTanımı.Items.Add("Aidat");
            }
        }

        private void TxtKdvOrani_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(TxtKdvOrani.Text, out decimal kdvOran) &&
                decimal.TryParse(TxtTutar.Text, out decimal tutar))
            {

                decimal kdvHaricTutar = tutar / (1 + (kdvOran / 100));
                TxtKdvHaricTutar.Text = kdvHaricTutar.ToString("0.##");

                decimal kdvTutari = tutar - kdvHaricTutar;
                TxtKdvTutariIslem.Text = kdvTutari.ToString("0.##");

                TxtToplamTutarIslem.Text = tutar.ToString("0.##");
            }
        }
    }
}
