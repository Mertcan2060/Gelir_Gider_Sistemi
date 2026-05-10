namespace Gelir_Gider_Sistemi
{
    partial class CariOzetDurum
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CariOzetDurum));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.filtreleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.raporAlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kapatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ComboCariDurumu = new System.Windows.Forms.ComboBox();
            this.TxtDevirBakiyesi = new System.Windows.Forms.TextBox();
            this.TxtAlacakDurumumuz = new System.Windows.Forms.TextBox();
            this.TxtBorcDurumumuz = new System.Windows.Forms.TextBox();
            this.TxtBakiye = new System.Windows.Forms.TextBox();
            this.TxtDurum = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.BtnFiltrele = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.filtreleToolStripMenuItem,
            this.raporAlToolStripMenuItem,
            this.kapatToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1368, 58);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // filtreleToolStripMenuItem
            // 
            this.filtreleToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("filtreleToolStripMenuItem.Image")));
            this.filtreleToolStripMenuItem.Name = "filtreleToolStripMenuItem";
            this.filtreleToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.filtreleToolStripMenuItem.Size = new System.Drawing.Size(88, 54);
            this.filtreleToolStripMenuItem.Text = "Filtrele";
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
            // kapatToolStripMenuItem
            // 
            this.kapatToolStripMenuItem.Image = global::Gelir_Gider_Sistemi.Properties.Resources.cross__2_;
            this.kapatToolStripMenuItem.Name = "kapatToolStripMenuItem";
            this.kapatToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.kapatToolStripMenuItem.Size = new System.Drawing.Size(82, 54);
            this.kapatToolStripMenuItem.Text = "Kapat";
            this.kapatToolStripMenuItem.Click += new System.EventHandler(this.kapatToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(9, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Cari Durumu";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(259, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Devir Bakiyesi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(493, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Alacak Durumumuz";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(745, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Borç Durumumuz";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(998, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "Bakiye";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(1190, 84);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Durum";
            // 
            // ComboCariDurumu
            // 
            this.ComboCariDurumu.FormattingEnabled = true;
            this.ComboCariDurumu.Location = new System.Drawing.Point(12, 103);
            this.ComboCariDurumu.Name = "ComboCariDurumu";
            this.ComboCariDurumu.Size = new System.Drawing.Size(128, 24);
            this.ComboCariDurumu.TabIndex = 7;
            // 
            // TxtDevirBakiyesi
            // 
            this.TxtDevirBakiyesi.Location = new System.Drawing.Point(262, 103);
            this.TxtDevirBakiyesi.Name = "TxtDevirBakiyesi";
            this.TxtDevirBakiyesi.Size = new System.Drawing.Size(211, 22);
            this.TxtDevirBakiyesi.TabIndex = 9;
            // 
            // TxtAlacakDurumumuz
            // 
            this.TxtAlacakDurumumuz.Location = new System.Drawing.Point(496, 103);
            this.TxtAlacakDurumumuz.Name = "TxtAlacakDurumumuz";
            this.TxtAlacakDurumumuz.Size = new System.Drawing.Size(211, 22);
            this.TxtAlacakDurumumuz.TabIndex = 10;
            // 
            // TxtBorcDurumumuz
            // 
            this.TxtBorcDurumumuz.Location = new System.Drawing.Point(748, 103);
            this.TxtBorcDurumumuz.Name = "TxtBorcDurumumuz";
            this.TxtBorcDurumumuz.Size = new System.Drawing.Size(211, 22);
            this.TxtBorcDurumumuz.TabIndex = 11;
            // 
            // TxtBakiye
            // 
            this.TxtBakiye.Location = new System.Drawing.Point(1001, 103);
            this.TxtBakiye.Name = "TxtBakiye";
            this.TxtBakiye.Size = new System.Drawing.Size(151, 22);
            this.TxtBakiye.TabIndex = 12;
            // 
            // TxtDurum
            // 
            this.TxtDurum.Location = new System.Drawing.Point(1193, 103);
            this.TxtDurum.Name = "TxtDurum";
            this.TxtDurum.Size = new System.Drawing.Size(136, 22);
            this.TxtDurum.TabIndex = 13;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 139);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1368, 474);
            this.dataGridView1.TabIndex = 14;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // BtnFiltrele
            // 
            this.BtnFiltrele.Image = ((System.Drawing.Image)(resources.GetObject("BtnFiltrele.Image")));
            this.BtnFiltrele.Location = new System.Drawing.Point(146, 96);
            this.BtnFiltrele.Name = "BtnFiltrele";
            this.BtnFiltrele.Size = new System.Drawing.Size(45, 37);
            this.BtnFiltrele.TabIndex = 8;
            this.BtnFiltrele.UseVisualStyleBackColor = true;
            this.BtnFiltrele.Click += new System.EventHandler(this.BtnFiltrele_Click);
            // 
            // CariOzetDurum
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1368, 613);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.TxtDurum);
            this.Controls.Add(this.TxtBakiye);
            this.Controls.Add(this.TxtBorcDurumumuz);
            this.Controls.Add(this.TxtAlacakDurumumuz);
            this.Controls.Add(this.TxtDevirBakiyesi);
            this.Controls.Add(this.BtnFiltrele);
            this.Controls.Add(this.ComboCariDurumu);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "CariOzetDurum";
            this.Text = "CariOzetDurum";
            this.Load += new System.EventHandler(this.CariOzetDurum_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem filtreleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem raporAlToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kapatToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox ComboCariDurumu;
        private System.Windows.Forms.Button BtnFiltrele;
        private System.Windows.Forms.TextBox TxtDevirBakiyesi;
        private System.Windows.Forms.TextBox TxtAlacakDurumumuz;
        private System.Windows.Forms.TextBox TxtBorcDurumumuz;
        private System.Windows.Forms.TextBox TxtBakiye;
        private System.Windows.Forms.TextBox TxtDurum;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}