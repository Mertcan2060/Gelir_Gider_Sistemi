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
using Excel = Microsoft.Office.Interop.Excel;

namespace Gelir_Gider_Sistemi
{
    public partial class CariAramaEkranı : Form
    {
        public CariAramaEkranı()
        {
            InitializeComponent();

        }
        public string SecilenCariUnvan { get; private set; }
        public string SecilenIslemTipi { get; private set; }
        public string SecilenBireyselKurumsal {  get; private set; }        

        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");
        private void formuKapatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cariSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                SecilenCariUnvan = dataGridView1.SelectedRows[0].Cells["CariUnvani"].Value?.ToString();
                SecilenIslemTipi = dataGridView1.SelectedRows[0].Cells["CariTipi"].Value?.ToString();
                SecilenBireyselKurumsal = dataGridView1.SelectedRows[0].Cells["BireyselKurumsal"].Value?.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lütfen bir cari seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void caToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = workbook.Sheets[1];

                for (int i = 1; i <= dataGridView1.Columns.Count; i++)
                {
                    worksheet.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
                }

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value?.ToString();
                    }
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Dosyası|*.xlsx";
                saveFileDialog.Title = "Cari Listesi Kaydet";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(saveFileDialog.FileName);
                    MessageBox.Show("Cari listesi başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                workbook.Close();
                excelApp.Quit();
            }
            else
            {
                MessageBox.Show("Kayıtlı cari bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CariAramaEkranı_Load(object sender, EventArgs e)
        {
            ComboBireyselKurumsal.Items.Add("Tümü");
            ComboBireyselKurumsal.Items.Add("Bireysel");
            ComboBireyselKurumsal.Items.Add("Kurumsal");
            ComboBireyselKurumsal.SelectedIndex = 0;

            ComboCariTipi.Items.Add("Tümü");
            ComboCariTipi.Items.Add("Müşteri");
            ComboCariTipi.Items.Add("Tedarikçi");
            ComboCariTipi.Items.Add("Müşteri ve Tedarikçi");
            ComboCariTipi.Items.Add("Personel");
            ComboCariTipi.SelectedIndex = 0;

            VerileriGetir();
            GlobalData.VerileriYukle(baglanti);
        }

        private void VerileriGetir()
        {
            string query = "SELECT * FROM Cari WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(TxtCariUnvani.Text))
            {
                query += " AND CariUnvani LIKE @CariUnvan";
            }

            if (ComboBireyselKurumsal.SelectedItem != null && ComboBireyselKurumsal.SelectedItem.ToString() != "Tümü")
            {
                query += " AND Bolge = @Bolge";
            }

            if (ComboCariTipi.SelectedItem != null && ComboCariTipi.SelectedItem.ToString() != "Tümü")
            {
                query += " AND CariTipi = @CariTipi";
            }

            using (SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False"))
            {
                using (SqlCommand komut = new SqlCommand(query, baglanti))
                {
                    if (!string.IsNullOrWhiteSpace(TxtCariUnvani.Text))
                    {
                        komut.Parameters.AddWithValue("@CariUnvan", "%" + TxtCariUnvani.Text + "%");
                    }
                    if (ComboBireyselKurumsal.SelectedItem != null && ComboBireyselKurumsal.SelectedItem.ToString() != "Tümü")
                    {
                        komut.Parameters.AddWithValue("@Bolge", ComboBireyselKurumsal.SelectedItem.ToString());
                    }
                    if (ComboCariTipi.SelectedItem != null && ComboCariTipi.SelectedItem.ToString() != "Tümü")
                    {
                        komut.Parameters.AddWithValue("@CariTipi", ComboCariTipi.SelectedItem.ToString());
                    }

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void ComboBireyselKurumsal_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerileriGetir();
        }

        private void ComboCariTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerileriGetir();
        }

        private void TxtCariUnvani_TextChanged(object sender, EventArgs e)
        {
            VerileriGetir();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SecilenCariUnvan = dataGridView1.Rows[e.RowIndex].Cells["CariUnvani"].Value?.ToString();
                SecilenIslemTipi = dataGridView1.Rows[e.RowIndex].Cells["CariTipi"].Value?.ToString();
                SecilenBireyselKurumsal = dataGridView1.Rows[e.RowIndex].Cells["BireyselKurumsal"].Value.ToString();    

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}