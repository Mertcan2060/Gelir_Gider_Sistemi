using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Gelir_Gider_Sistemi
{
    public partial class CariTanimEkrani : Form
    {
        public CariTanimEkrani()
        {
            InitializeComponent();
        }

        public class SecilenCari
        {
            public string CariKodu { get; set; }
            public string CariTipi { get; set; }
            public string CariUnvani { get; set; }
            public string YetkiliKisi { get; set; }
            public string VergiDairesi { get; set; }
            public string VergiTCKimlikNo { get; set; }
            public string Ulke { get; set; }
            public string Sehir { get; set; }
            public string Ilce { get; set; }
            public string CariAdres { get; set; }
            public string TelefonNumarasi { get; set; }
            public string FaksNumarasi { get; set; }
            public string GsmNumarasi { get; set; }
            public string EpostaAdresi { get; set; }
            public string WebSitesi { get; set; }
            public string CariDurum { get; set; }
            public string Bolge { get; set; }
            public string SatisTemsilcisi { get; set; }
            public string EkAlan { get; set; }
        }

        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");

        private void formuKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cariKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(TxtCariKodu.Text) ||
                string.IsNullOrWhiteSpace(TxtCariUnvani.Text) ||
                string.IsNullOrWhiteSpace(ComboCariTipi.Text))
            {
                MessageBox.Show("Lütfen Cari Kodu, Unvanı ve Tipi gibi zorunlu alanları doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                baglanti.Open();

                SqlCommand kontrolKomut = new SqlCommand("SELECT COUNT(*) FROM Cari WHERE CariKodu = @CariKodu", baglanti);
                kontrolKomut.Parameters.AddWithValue("@CariKodu", TxtCariKodu.Text);
                int kayitSayisi = (int)kontrolKomut.ExecuteScalar();

                SqlCommand komut;

                if (kayitSayisi > 0)
                {
                    komut = new SqlCommand(@"UPDATE Cari SET 
                CariTipi = @P2,
                CariUnvani = @P3,
                YetkiliKisi = @P4,
                VergiDairesi = @P5,
                VergiTCKimlikNo = @P6,
                Ulke = @P7,
                Sehir = @P8,
                Ilce = @P9,
                CariAdres = @P10,
                TelefonNumarasi = @P11,
                FaksNumarasi = @P12,
                GsmNumarasi = @P13,
                EpostaAdresi = @P14,
                WebSitesi = @P15,
                CariDurum = @P16,
                Bolge = @P17,
                SatisTemsilcisi = @P18,
                EkAlan = @P19
                WHERE CariKodu = @P1", baglanti);
                }
                else
                {
                    komut = new SqlCommand(@"INSERT INTO Cari 
                (CariKodu, CariTipi, CariUnvani, YetkiliKisi, VergiDairesi, VergiTCKimlikNo, Ulke, Sehir, Ilce, CariAdres, TelefonNumarasi, FaksNumarasi, GsmNumarasi, EpostaAdresi, WebSitesi, CariDurum, Bolge, SatisTemsilcisi, EkAlan)
                VALUES 
                (@P1, @P2, @P3, @P4, @P5, @P6, @P7, @P8, @P9, @P10, @P11, @P12, @P13, @P14, @P15, @P16, @P17, @P18, @P19)", baglanti);
                }

                komut.Parameters.AddWithValue("@P1", TxtCariKodu.Text);
                komut.Parameters.AddWithValue("@P2", ComboCariTipi.Text);
                komut.Parameters.AddWithValue("@P3", TxtCariUnvani.Text);
                komut.Parameters.AddWithValue("@P4", TxtYetkiliKisi.Text);
                komut.Parameters.AddWithValue("@P5", TxtVergiDairesi.Text);
                komut.Parameters.AddWithValue("@P6", TxtVergiTCNumarasi.Text);
                komut.Parameters.AddWithValue("@P7", ComboUlke.Text);
                komut.Parameters.AddWithValue("@P8", ComboSehir.Text);
                komut.Parameters.AddWithValue("@P9", ComboIlce.Text);
                komut.Parameters.AddWithValue("@P10", TxtCariAdres.Text);
                komut.Parameters.AddWithValue("@P11", TxtTelefonNumarasi.Text);
                komut.Parameters.AddWithValue("@P12", TxtFaksNumarasi.Text);
                komut.Parameters.AddWithValue("@P13", TxtGsmNumarasi.Text);
                komut.Parameters.AddWithValue("@P14", TxtEpostaAdresi.Text);
                komut.Parameters.AddWithValue("@P15", TxtWebSitesi.Text);
                komut.Parameters.AddWithValue("@P16", ComboCariDurum.Text);
                komut.Parameters.AddWithValue("@P17", ComboBolge.Text);
                komut.Parameters.AddWithValue("@P18", ComboSatisTemsilcisi.Text);
                komut.Parameters.AddWithValue("@P19", ComboEkAlan.Text);
                komut.ExecuteNonQuery();

                string mesaj = (kayitSayisi > 0) ? "Cari kaydı güncellendi." : "Cari kaydı eklendi.";
                MessageBox.Show(mesaj);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
        }

        private void CariTanimEkrani_Load(object sender, EventArgs e)
        {
            ComboBireyselKurumsal.Items.Add("Bireysel");
            ComboBireyselKurumsal.Items.Add("Kurumsal");
            ComboCariDurum.Items.Add("Aktif");
            ComboCariDurum.Items.Add("Pasif");
            ComboBolge.Items.Add("E-Ticaret");
            ComboBolge.Items.Add("Web");
            ComboBolge.Items.Add("Kurumsal");
            ComboBolge.Items.Add("Bireysel");
            ComboCariTipi.Items.Add("Müşteri");
            ComboCariTipi.Items.Add("Tedarikçi");
            ComboCariTipi.Items.Add("Müşteri ve Tedarikçi");
            ComboCariTipi.Items.Add("Personel");

            string dosyaYolu = @"C:\Users\mertc\OneDrive\Masaüstü\Projeler\Gelir_Gider_Sistemi\Gelir_Gider_Sistemi\bin\Debug\Ulkeler.txt";
            GlobalData.VerileriYukle(dosyaYolu);

            var ulkeler = new List<string> { "Seçiniz..." };
            ulkeler.AddRange(GlobalData.UlkeSehirIlce.Keys.ToList());
            ComboUlke.DataSource = ulkeler;

            ComboSehir.DataSource = new List<string> { "Seçiniz..." };
            ComboIlce.DataSource = new List<string> { "Seçiniz..." };

            ComboUlke.SelectedIndexChanged += (s, args) =>
            {
                if (ComboUlke.SelectedIndex <= 0)
                {
                    ComboSehir.DataSource = new List<string> { "Seçiniz..." };
                    ComboIlce.DataSource = new List<string> { "Seçiniz..." };
                    return;
                }

                if (GlobalData.UlkeSehirIlce.TryGetValue(ComboUlke.Text, out var sehirler))
                {
                    var sehirListesi = new List<string> { "Seçiniz..." };
                    sehirListesi.AddRange(sehirler.Keys);
                    ComboSehir.DataSource = sehirListesi;
                    ComboIlce.DataSource = new List<string> { "Seçiniz..." };
                }
            };

            ComboSehir.SelectedIndexChanged += (s, args) =>
            {
                if (ComboSehir.SelectedIndex <= 0)
                {
                    ComboIlce.DataSource = new List<string> { "Seçiniz..." };
                    return;
                }

                if (GlobalData.UlkeSehirIlce.TryGetValue(ComboUlke.Text, out var sehirler))
                {
                    if (sehirler.TryGetValue(ComboSehir.Text, out var ilceler))
                    {
                        var ilceListesi = new List<string> { "Seçiniz..." };
                        ilceListesi.AddRange(ilceler);
                        ComboIlce.DataSource = ilceListesi;
                    }
                }
            };

            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT EkAlan FROM RaporAlanlari", baglanti);
                SqlDataReader reader = komut.ExecuteReader();

                ComboEkAlan.Items.Clear();
                while (reader.Read())
                {
                    ComboEkAlan.Items.Add(reader["EkAlan"].ToString());
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ek Alanlar yüklenirken hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }

            EkAlanlariYukle();
        }

        private void BtnCariArama_Click(object sender, EventArgs e)
        {
            CariAramaEkranı cariArama = new CariAramaEkranı();
            if (cariArama.ShowDialog() == DialogResult.OK)
            {
                TxtCariUnvani.Text = cariArama.SecilenCariUnvan;
            }
        }

        private void ComboUlke_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilenUlke = ComboUlke.SelectedItem?.ToString();
            if (secilenUlke != null && GlobalData.UlkeSehirIlce.ContainsKey(secilenUlke))
            {
                ComboSehir.DataSource = new BindingSource(GlobalData.UlkeSehirIlce[secilenUlke].Keys.ToList(), null);
                ComboIlce.DataSource = null;
            }
        }

        private void ComboSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilenUlke = ComboUlke.SelectedItem?.ToString();
            string secilenSehir = ComboSehir.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(secilenUlke) && !string.IsNullOrEmpty(secilenSehir) &&
                GlobalData.UlkeSehirIlce.ContainsKey(secilenUlke) &&
                GlobalData.UlkeSehirIlce[secilenUlke].ContainsKey(secilenSehir))
            {
                ComboIlce.DataSource = new BindingSource(GlobalData.UlkeSehirIlce[secilenUlke][secilenSehir], null);
            }
        }

        public static class GlobalData
        {
            public static Dictionary<string, Dictionary<string, List<string>>> UlkeSehirIlce = new Dictionary<string, Dictionary<string, List<string>>>();

            public static void VerileriYukle(string dosyaYolu)
            {
                if (!File.Exists(dosyaYolu))
                    return;

                var satirlar = File.ReadAllLines(dosyaYolu);

                foreach (var satir in satirlar)
                {
                    var parcalar = satir.Split('|');
                    if (parcalar.Length != 3) continue;

                    var ulke = parcalar[0].Trim();
                    var sehir = parcalar[1].Trim();
                    var ilce = parcalar[2].Trim();

                    if (!UlkeSehirIlce.ContainsKey(ulke))
                        UlkeSehirIlce[ulke] = new Dictionary<string, List<string>>();

                    if (!UlkeSehirIlce[ulke].ContainsKey(sehir))
                        UlkeSehirIlce[ulke][sehir] = new List<string>();

                    if (!UlkeSehirIlce[ulke][sehir].Contains(ilce))
                        UlkeSehirIlce[ulke][sehir].Add(ilce);
                }
            }
        }

        private void EkAlanlariYukle()
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT EkAlan FROM Cari", baglanti);
                SqlDataReader reader = komut.ExecuteReader();

                ComboEkAlan.Items.Clear();
                while (reader.Read())
                {
                    ComboEkAlan.Items.Add(reader["EkAlan"].ToString());
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ek Alanlar yüklenirken hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
        }

    }
}
