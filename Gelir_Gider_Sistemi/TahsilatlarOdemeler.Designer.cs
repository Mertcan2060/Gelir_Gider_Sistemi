namespace Gelir_Gider_Sistemi
{
    partial class TahsilatlarOdemeler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TahsilatlarOdemeler));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tahsilatÖdemeSeçToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.raporAlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formUKapatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.DTBaslangicTarihi = new System.Windows.Forms.DateTimePicker();
            this.DTBitisTarihi = new System.Windows.Forms.DateTimePicker();
            this.ComboIslemTipi = new System.Windows.Forms.ComboBox();
            this.TxtCariUnvani = new System.Windows.Forms.TextBox();
            this.TxtToplamTahsilat = new System.Windows.Forms.TextBox();
            this.TxtToplamOdeme = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tahsilatÖdemeSeçToolStripMenuItem,
            this.raporAlToolStripMenuItem,
            this.formUKapatToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1292, 58);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tahsilatÖdemeSeçToolStripMenuItem
            // 
            this.tahsilatÖdemeSeçToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("tahsilatÖdemeSeçToolStripMenuItem.Image")));
            this.tahsilatÖdemeSeçToolStripMenuItem.Name = "tahsilatÖdemeSeçToolStripMenuItem";
            this.tahsilatÖdemeSeçToolStripMenuItem.Padding = new System.Windows.Forms.Padding(5, 0, 5, 30);
            this.tahsilatÖdemeSeçToolStripMenuItem.Size = new System.Drawing.Size(182, 54);
            this.tahsilatÖdemeSeçToolStripMenuItem.Text = "Tahsilat / Ödeme Seç";
            this.tahsilatÖdemeSeçToolStripMenuItem.Click += new System.EventHandler(this.tahsilatÖdemeSeçToolStripMenuItem_Click);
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
            this.formUKapatToolStripMenuItem.Size = new System.Drawing.Size(131, 54);
            this.formUKapatToolStripMenuItem.Text = "Form\'u Kapat";
            this.formUKapatToolStripMenuItem.Click += new System.EventHandler(this.formUKapatToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Başlangıç Tarihi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(267, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bitiş Tarihi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(547, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "İşlem Tipi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(792, 89);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Cari Unvanı ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(792, 165);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 16);
            this.label5.TabIndex = 5;
            this.label5.Text = "Toplam Tahsilat";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(1037, 165);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Toplam Ödeme";
            // 
            // DTBaslangicTarihi
            // 
            this.DTBaslangicTarihi.Location = new System.Drawing.Point(15, 108);
            this.DTBaslangicTarihi.Name = "DTBaslangicTarihi";
            this.DTBaslangicTarihi.Size = new System.Drawing.Size(200, 22);
            this.DTBaslangicTarihi.TabIndex = 7;
            // 
            // DTBitisTarihi
            // 
            this.DTBitisTarihi.Location = new System.Drawing.Point(270, 108);
            this.DTBitisTarihi.Name = "DTBitisTarihi";
            this.DTBitisTarihi.Size = new System.Drawing.Size(200, 22);
            this.DTBitisTarihi.TabIndex = 8;
            // 
            // ComboIslemTipi
            // 
            this.ComboIslemTipi.FormattingEnabled = true;
            this.ComboIslemTipi.Location = new System.Drawing.Point(550, 108);
            this.ComboIslemTipi.Name = "ComboIslemTipi";
            this.ComboIslemTipi.Size = new System.Drawing.Size(189, 24);
            this.ComboIslemTipi.TabIndex = 9;
            // 
            // TxtCariUnvani
            // 
            this.TxtCariUnvani.Location = new System.Drawing.Point(795, 108);
            this.TxtCariUnvani.Name = "TxtCariUnvani";
            this.TxtCariUnvani.Size = new System.Drawing.Size(434, 22);
            this.TxtCariUnvani.TabIndex = 10;
            // 
            // TxtToplamTahsilat
            // 
            this.TxtToplamTahsilat.Location = new System.Drawing.Point(795, 184);
            this.TxtToplamTahsilat.Name = "TxtToplamTahsilat";
            this.TxtToplamTahsilat.Size = new System.Drawing.Size(189, 22);
            this.TxtToplamTahsilat.TabIndex = 11;
            // 
            // TxtToplamOdeme
            // 
            this.TxtToplamOdeme.Location = new System.Drawing.Point(1040, 184);
            this.TxtToplamOdeme.Name = "TxtToplamOdeme";
            this.TxtToplamOdeme.Size = new System.Drawing.Size(189, 22);
            this.TxtToplamOdeme.TabIndex = 12;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 236);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1292, 388);
            this.dataGridView1.TabIndex = 13;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // TahsilatlarOdemeler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1292, 624);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.TxtToplamOdeme);
            this.Controls.Add(this.TxtToplamTahsilat);
            this.Controls.Add(this.TxtCariUnvani);
            this.Controls.Add(this.ComboIslemTipi);
            this.Controls.Add(this.DTBitisTarihi);
            this.Controls.Add(this.DTBaslangicTarihi);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TahsilatlarOdemeler";
            this.Text = "Tahsilatlar/Ödemeler";
            this.Load += new System.EventHandler(this.TahsilatlarOdemeler_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tahsilatÖdemeSeçToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem raporAlToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formUKapatToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker DTBaslangicTarihi;
        private System.Windows.Forms.DateTimePicker DTBitisTarihi;
        private System.Windows.Forms.ComboBox ComboIslemTipi;
        private System.Windows.Forms.TextBox TxtCariUnvani;
        private System.Windows.Forms.TextBox TxtToplamTahsilat;
        private System.Windows.Forms.TextBox TxtToplamOdeme;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}