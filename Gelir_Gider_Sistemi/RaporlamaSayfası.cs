using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;
using SystemFont = System.Drawing.Font;
using iTextFont = iTextSharp.text.Font;
using System.Drawing.Printing;
using DrawRect = System.Drawing.Rectangle;
using PdfRect = iTextSharp.text.Rectangle;


namespace Gelir_Gider_Sistemi
{
    public partial class RaporlamaSayfası : Form
    {
        public RaporlamaSayfası()
        {
            InitializeComponent();
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage);
        }
        SqlConnection baglanti = new SqlConnection("Data Source=MERTCAN\\SQLEXPRESS;Initial Catalog=Gelir-Gider_Sistemi;Integrated Security=True;Encrypt=False");

        private string secilenCari;
        private DateTime baslangicTarihi;
        private DateTime bitisTarihi;
        private string raporAlani;
        private string raporDetayi;
        private bool detayGosterilsinMi;

        public RaporlamaSayfası(string secilenCari, DateTime baslangicTarihi, DateTime bitisTarihi, string raporAlani, string raporDetayi, bool detayGosterilsinMi)
        {
            InitializeComponent();
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage);

            this.secilenCari = secilenCari;
            this.baslangicTarihi = baslangicTarihi;
            this.bitisTarihi = bitisTarihi;
            this.raporAlani = raporAlani;
            this.raporDetayi = raporDetayi;
            this.detayGosterilsinMi = detayGosterilsinMi;

            this.Load += RaporlamaSayfası_Load;
        }

        private void excelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var excelApp = new Microsoft.Office.Interop.Excel.Application();
            excelApp.Visible = true;
            var workbook = excelApp.Workbooks.Add();
            var sheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets[1];

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                sheet.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    sheet.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value?.ToString();
        }

        private void pDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Document doc = new Document();
            PdfWriter.GetInstance(doc, new FileStream("GelirGiderRapor.pdf", FileMode.Create));
            doc.Open();

            PdfPTable table = new PdfPTable(dataGridView1.Columns.Count);

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                table.AddCell(new Phrase(col.HeaderText));

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                    foreach (DataGridViewCell cell in row.Cells)
                        table.AddCell(new Phrase(cell.Value?.ToString()));
            }

            doc.Add(table);
            doc.Close();
            MessageBox.Show("PDF başarıyla kaydedildi.");
        }

        private void wordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var wordApp = new Microsoft.Office.Interop.Word.Application();
            wordApp.Visible = true;
            var doc = wordApp.Documents.Add();
            var para = doc.Content.Paragraphs.Add();

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                para.Range.Text += col.HeaderText + "\t";
            para.Range.Text += "\n";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                        para.Range.Text += cell.Value?.ToString() + "\t";
                    para.Range.Text += "\n";
                }
            }
        }

        private void TSComboBoyut_Click(object sender, EventArgs e)
        {
            if (TSComboBoyut.SelectedItem != null)
            {
                string secilenDeger = TSComboBoyut.SelectedItem.ToString().Replace("%", "");
                float oran = float.Parse(secilenDeger) / 100;

                dataGridView1.DefaultCellStyle.Font = new SystemFont("Arial", 10 * oran);
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Label || ctrl is Button || ctrl is TextBox)
                        ctrl.Font = new SystemFont(ctrl.Font.FontFamily, 10 * oran);

                }
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM FinansHareketleri", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private PrintDocument printDocument = new PrintDocument();

        private void TSBtnYazdir_Click(object sender, EventArgs e)
        {
            PrintDialog pd = new PrintDialog { Document = printDocument };
            if (pd.ShowDialog() == DialogResult.OK)
                printDocument.Print();
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap bmp = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));
            e.Graphics.DrawImage(bmp, 0, 0);
        }

        private void TSBtnIkiGeriGit_Click(object sender, EventArgs e)
        {
            sayac -= 2;
            TsLblIleriSayi.Text = sayac.ToString();
        }

        private void TSBtnGeriGit_Click(object sender, EventArgs e)
        {
            if (sayac > 1) 
            {
                sayac--;
                TsLblIleriSayi.Text = sayac.ToString();
            }
        }
        private void TSBtnIleriGit_Click(object sender, EventArgs e)
        {
            sayac++;
            TsLblIleriSayi.Text = sayac.ToString();
        }
        private void TSBtnIkiIleriGit_Click(object sender, EventArgs e)
        {
            sayac += 2; 
            TsLblIleriSayi.Text = sayac.ToString();
        }
        private int sayac = 1;
        private void RaporlamaSayfası_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM FinansHareketleri WHERE Tarih BETWEEN @Baslangic AND @Bitis";

                if (!string.IsNullOrEmpty(secilenCari))
                    query += " AND CariUnvan = @Cari";

                if (raporAlani != "Hepsi")
                    query += " AND EkAlan = @EkAlan";

                if (raporDetayi != "Hepsi")
                    query += " AND Durum = @Durum";

                using (SqlCommand cmd = new SqlCommand(query, baglanti))
                {
                    cmd.Parameters.AddWithValue("@Baslangic", baslangicTarihi);
                    cmd.Parameters.AddWithValue("@Bitis", bitisTarihi);

                    if (!string.IsNullOrEmpty(secilenCari))
                        cmd.Parameters.AddWithValue("@Cari", secilenCari);

                    if (raporAlani != "Hepsi")
                        cmd.Parameters.AddWithValue("@Alan", raporAlani);

                    if (raporDetayi != "Hepsi")
                        cmd.Parameters.AddWithValue("@Durum", raporDetayi);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler getirilirken hata oluştu: " + ex.Message);
            }

            TSComboBoyut.Items.AddRange(new object[] { "50%", "75%", "100%", "125%", "150%", "200%" });
            TSComboBoyut.SelectedIndex = 2;
            TsLblIleriSayi.Text = sayac.ToString();
        }

        private void TSBtnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}