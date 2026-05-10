namespace Gelir_Gider_Sistemi
{
    partial class CariAramaEkranı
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CariAramaEkranı));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cariSeçToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.caToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formuKapatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ComboBireyselKurumsal = new System.Windows.Forms.ComboBox();
            this.ComboCariTipi = new System.Windows.Forms.ComboBox();
            this.TxtCariUnvani = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cariSeçToolStripMenuItem,
            this.caToolStripMenuItem,
            this.formuKapatToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1432, 58);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // cariSeçToolStripMenuItem
            // 
            this.cariSeçToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("cariSeçToolStripMenuItem.Image")));
            this.cariSeçToolStripMenuItem.Name = "cariSeçToolStripMenuItem";
            this.cariSeçToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.cariSeçToolStripMenuItem.Size = new System.Drawing.Size(96, 54);
            this.cariSeçToolStripMenuItem.Text = "Cari Seç";
            this.cariSeçToolStripMenuItem.Click += new System.EventHandler(this.cariSeçToolStripMenuItem_Click);
            // 
            // caToolStripMenuItem
            // 
            this.caToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("caToolStripMenuItem.Image")));
            this.caToolStripMenuItem.Name = "caToolStripMenuItem";
            this.caToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.caToolStripMenuItem.Size = new System.Drawing.Size(131, 54);
            this.caToolStripMenuItem.Text = "Cari Listesi Al";
            this.caToolStripMenuItem.Click += new System.EventHandler(this.caToolStripMenuItem_Click);
            // 
            // formuKapatToolStripMenuItem
            // 
            this.formuKapatToolStripMenuItem.Image = global::Gelir_Gider_Sistemi.Properties.Resources.cross__2_;
            this.formuKapatToolStripMenuItem.Name = "formuKapatToolStripMenuItem";
            this.formuKapatToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.formuKapatToolStripMenuItem.Size = new System.Drawing.Size(131, 54);
            this.formuKapatToolStripMenuItem.Text = "Form\'u Kapat";
            this.formuKapatToolStripMenuItem.Click += new System.EventHandler(this.formuKapatToolStripMenuItem_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 215);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1432, 437);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(274, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Bireysel/Kurumsal";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(513, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Cari Tipi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(791, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Cari Unvanı";
            // 
            // ComboBireyselKurumsal
            // 
            this.ComboBireyselKurumsal.FormattingEnabled = true;
            this.ComboBireyselKurumsal.Location = new System.Drawing.Point(277, 121);
            this.ComboBireyselKurumsal.Name = "ComboBireyselKurumsal";
            this.ComboBireyselKurumsal.Size = new System.Drawing.Size(129, 24);
            this.ComboBireyselKurumsal.TabIndex = 5;
            this.ComboBireyselKurumsal.SelectedIndexChanged += new System.EventHandler(this.ComboBireyselKurumsal_SelectedIndexChanged);
            // 
            // ComboCariTipi
            // 
            this.ComboCariTipi.FormattingEnabled = true;
            this.ComboCariTipi.Location = new System.Drawing.Point(516, 121);
            this.ComboCariTipi.Name = "ComboCariTipi";
            this.ComboCariTipi.Size = new System.Drawing.Size(197, 24);
            this.ComboCariTipi.TabIndex = 6;
            this.ComboCariTipi.SelectedIndexChanged += new System.EventHandler(this.ComboCariTipi_SelectedIndexChanged);
            // 
            // TxtCariUnvani
            // 
            this.TxtCariUnvani.Location = new System.Drawing.Point(794, 121);
            this.TxtCariUnvani.Name = "TxtCariUnvani";
            this.TxtCariUnvani.Size = new System.Drawing.Size(479, 22);
            this.TxtCariUnvani.TabIndex = 7;
            this.TxtCariUnvani.TextChanged += new System.EventHandler(this.TxtCariUnvani_TextChanged);
            // 
            // CariAramaEkranı
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1432, 652);
            this.Controls.Add(this.TxtCariUnvani);
            this.Controls.Add(this.ComboCariTipi);
            this.Controls.Add(this.ComboBireyselKurumsal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "CariAramaEkranı";
            this.Text = "CARİ ARAMA EKRANI";
            this.Load += new System.EventHandler(this.CariAramaEkranı_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cariSeçToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem caToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formuKapatToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ComboBireyselKurumsal;
        private System.Windows.Forms.ComboBox ComboCariTipi;
        private System.Windows.Forms.TextBox TxtCariUnvani;
    }
}