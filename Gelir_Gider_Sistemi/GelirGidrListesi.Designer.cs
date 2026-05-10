namespace Gelir_Gider_Sistemi
{
    partial class GelirGidrListesi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GelirGidrListesi));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.gelirGiderSeçToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.raporAlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formUKapatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.ComboIslemTipi = new System.Windows.Forms.ComboBox();
            this.TxtCariUnvani = new System.Windows.Forms.TextBox();
            this.TxtToplamGelir = new System.Windows.Forms.TextBox();
            this.TxtToplamGider = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gelirGiderSeçToolStripMenuItem,
            this.raporAlToolStripMenuItem,
            this.formUKapatToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1436, 58);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // gelirGiderSeçToolStripMenuItem
            // 
            this.gelirGiderSeçToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("gelirGiderSeçToolStripMenuItem.Image")));
            this.gelirGiderSeçToolStripMenuItem.Name = "gelirGiderSeçToolStripMenuItem";
            this.gelirGiderSeçToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.gelirGiderSeçToolStripMenuItem.Size = new System.Drawing.Size(143, 54);
            this.gelirGiderSeçToolStripMenuItem.Text = "Gelir-Gider Seç";
            this.gelirGiderSeçToolStripMenuItem.Click += new System.EventHandler(this.gelirGiderSeçToolStripMenuItem_Click);
            // 
            // raporAlToolStripMenuItem
            // 
            this.raporAlToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("raporAlToolStripMenuItem.Image")));
            this.raporAlToolStripMenuItem.Name = "raporAlToolStripMenuItem";
            this.raporAlToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.raporAlToolStripMenuItem.Size = new System.Drawing.Size(101, 54);
            this.raporAlToolStripMenuItem.Text = "Rapor Al";
            this.raporAlToolStripMenuItem.Click += new System.EventHandler(this.raporAlToolStripMenuItem_Click);
            // 
            // formUKapatToolStripMenuItem
            // 
            this.formUKapatToolStripMenuItem.Image = global::Gelir_Gider_Sistemi.Properties.Resources.cross__2_;
            this.formUKapatToolStripMenuItem.Name = "formUKapatToolStripMenuItem";
            this.formUKapatToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.formUKapatToolStripMenuItem.Size = new System.Drawing.Size(135, 54);
            this.formUKapatToolStripMenuItem.Text = "Form\' u Kapat";
            this.formUKapatToolStripMenuItem.Click += new System.EventHandler(this.formUKapatToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Başlangıç Tarihi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(269, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bitiş Tarihi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(522, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "İşlem Tipi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(756, 73);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Cari Unvanı";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(1049, 73);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "Toplam Gelir";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(1265, 73);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Toplam Gider";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(15, 92);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker1.TabIndex = 7;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(262, 92);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker2.TabIndex = 8;
            // 
            // ComboIslemTipi
            // 
            this.ComboIslemTipi.FormattingEnabled = true;
            this.ComboIslemTipi.Location = new System.Drawing.Point(525, 92);
            this.ComboIslemTipi.Name = "ComboIslemTipi";
            this.ComboIslemTipi.Size = new System.Drawing.Size(185, 24);
            this.ComboIslemTipi.TabIndex = 9;
            this.ComboIslemTipi.SelectedIndexChanged += new System.EventHandler(this.ComboIslemTipi_SelectedIndexChanged);
            // 
            // TxtCariUnvani
            // 
            this.TxtCariUnvani.Location = new System.Drawing.Point(759, 92);
            this.TxtCariUnvani.Name = "TxtCariUnvani";
            this.TxtCariUnvani.Size = new System.Drawing.Size(249, 22);
            this.TxtCariUnvani.TabIndex = 10;
            // 
            // TxtToplamGelir
            // 
            this.TxtToplamGelir.Location = new System.Drawing.Point(1052, 92);
            this.TxtToplamGelir.Name = "TxtToplamGelir";
            this.TxtToplamGelir.Size = new System.Drawing.Size(175, 22);
            this.TxtToplamGelir.TabIndex = 11;
            // 
            // TxtToplamGider
            // 
            this.TxtToplamGider.Location = new System.Drawing.Point(1268, 92);
            this.TxtToplamGider.Name = "TxtToplamGider";
            this.TxtToplamGider.Size = new System.Drawing.Size(147, 22);
            this.TxtToplamGider.TabIndex = 12;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 142);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1436, 508);
            this.dataGridView1.TabIndex = 13;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dataGridView1_RowPrePaint);
            // 
            // GelirGidrListesi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1436, 651);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.TxtToplamGider);
            this.Controls.Add(this.TxtToplamGelir);
            this.Controls.Add(this.TxtCariUnvani);
            this.Controls.Add(this.ComboIslemTipi);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GelirGidrListesi";
            this.Text = "Gelir-Gider Listesi";
            this.Load += new System.EventHandler(this.GelirGidrListesi_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem gelirGiderSeçToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem raporAlToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formUKapatToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.ComboBox ComboIslemTipi;
        private System.Windows.Forms.TextBox TxtCariUnvani;
        private System.Windows.Forms.TextBox TxtToplamGelir;
        private System.Windows.Forms.TextBox TxtToplamGider;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}