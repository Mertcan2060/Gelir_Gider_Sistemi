namespace Gelir_Gider_Sistemi
{
    partial class TahsilatOdemeFormu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TahsilatOdemeFormu));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BtnKapat = new System.Windows.Forms.Button();
            this.BtnSil = new System.Windows.Forms.Button();
            this.BtnEkleGuncelle = new System.Windows.Forms.Button();
            this.ComboIslemTipi = new System.Windows.Forms.ComboBox();
            this.DTBelgeIslemTarihi = new System.Windows.Forms.DateTimePicker();
            this.TxtTahsilatOdemeAciklama = new System.Windows.Forms.TextBox();
            this.TxtTutarTL = new System.Windows.Forms.TextBox();
            this.TxtCariUnvani = new System.Windows.Forms.TextBox();
            this.BtnCariArama = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BtnKapat);
            this.groupBox1.Controls.Add(this.BtnSil);
            this.groupBox1.Controls.Add(this.BtnEkleGuncelle);
            this.groupBox1.Controls.Add(this.ComboIslemTipi);
            this.groupBox1.Controls.Add(this.DTBelgeIslemTarihi);
            this.groupBox1.Controls.Add(this.TxtTahsilatOdemeAciklama);
            this.groupBox1.Controls.Add(this.TxtTutarTL);
            this.groupBox1.Controls.Add(this.TxtCariUnvani);
            this.groupBox1.Controls.Add(this.BtnCariArama);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1054, 321);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tahsilat-Ödeme Bilgileri";
            // 
            // BtnKapat
            // 
            this.BtnKapat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnKapat.Image = global::Gelir_Gider_Sistemi.Properties.Resources.cross__2_;
            this.BtnKapat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnKapat.Location = new System.Drawing.Point(839, 263);
            this.BtnKapat.Name = "BtnKapat";
            this.BtnKapat.Size = new System.Drawing.Size(197, 44);
            this.BtnKapat.TabIndex = 13;
            this.BtnKapat.Text = "Kapat";
            this.BtnKapat.UseVisualStyleBackColor = true;
            this.BtnKapat.Click += new System.EventHandler(this.BtnKapat_Click);
            // 
            // BtnSil
            // 
            this.BtnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnSil.Image = ((System.Drawing.Image)(resources.GetObject("BtnSil.Image")));
            this.BtnSil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnSil.Location = new System.Drawing.Point(617, 263);
            this.BtnSil.Name = "BtnSil";
            this.BtnSil.Size = new System.Drawing.Size(197, 44);
            this.BtnSil.TabIndex = 12;
            this.BtnSil.Text = "Sil";
            this.BtnSil.UseVisualStyleBackColor = true;
            this.BtnSil.Click += new System.EventHandler(this.BtnSil_Click);
            // 
            // BtnEkleGuncelle
            // 
            this.BtnEkleGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnEkleGuncelle.Image = ((System.Drawing.Image)(resources.GetObject("BtnEkleGuncelle.Image")));
            this.BtnEkleGuncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnEkleGuncelle.Location = new System.Drawing.Point(390, 263);
            this.BtnEkleGuncelle.Name = "BtnEkleGuncelle";
            this.BtnEkleGuncelle.Size = new System.Drawing.Size(197, 44);
            this.BtnEkleGuncelle.TabIndex = 11;
            this.BtnEkleGuncelle.Text = "Ekle/Güncelle";
            this.BtnEkleGuncelle.UseVisualStyleBackColor = true;
            this.BtnEkleGuncelle.Click += new System.EventHandler(this.BtnEkleGuncelle_Click);
            // 
            // ComboIslemTipi
            // 
            this.ComboIslemTipi.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ComboIslemTipi.FormattingEnabled = true;
            this.ComboIslemTipi.Location = new System.Drawing.Point(861, 89);
            this.ComboIslemTipi.Name = "ComboIslemTipi";
            this.ComboIslemTipi.Size = new System.Drawing.Size(121, 24);
            this.ComboIslemTipi.TabIndex = 10;
            // 
            // DTBelgeIslemTarihi
            // 
            this.DTBelgeIslemTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.DTBelgeIslemTarihi.Location = new System.Drawing.Point(51, 90);
            this.DTBelgeIslemTarihi.Name = "DTBelgeIslemTarihi";
            this.DTBelgeIslemTarihi.Size = new System.Drawing.Size(236, 22);
            this.DTBelgeIslemTarihi.TabIndex = 9;
            // 
            // TxtTahsilatOdemeAciklama
            // 
            this.TxtTahsilatOdemeAciklama.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtTahsilatOdemeAciklama.Location = new System.Drawing.Point(436, 197);
            this.TxtTahsilatOdemeAciklama.Name = "TxtTahsilatOdemeAciklama";
            this.TxtTahsilatOdemeAciklama.Size = new System.Drawing.Size(546, 22);
            this.TxtTahsilatOdemeAciklama.TabIndex = 8;
            // 
            // TxtTutarTL
            // 
            this.TxtTutarTL.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtTutarTL.Location = new System.Drawing.Point(51, 197);
            this.TxtTutarTL.Name = "TxtTutarTL";
            this.TxtTutarTL.Size = new System.Drawing.Size(236, 22);
            this.TxtTutarTL.TabIndex = 7;
            // 
            // TxtCariUnvani
            // 
            this.TxtCariUnvani.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TxtCariUnvani.Location = new System.Drawing.Point(436, 90);
            this.TxtCariUnvani.Name = "TxtCariUnvani";
            this.TxtCariUnvani.Size = new System.Drawing.Size(393, 22);
            this.TxtCariUnvani.TabIndex = 6;
            this.TxtCariUnvani.TextChanged += new System.EventHandler(this.TxtCariUnvani_TextChanged);
            // 
            // BtnCariArama
            // 
            this.BtnCariArama.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnCariArama.Image = ((System.Drawing.Image)(resources.GetObject("BtnCariArama.Image")));
            this.BtnCariArama.Location = new System.Drawing.Point(382, 60);
            this.BtnCariArama.Name = "BtnCariArama";
            this.BtnCariArama.Size = new System.Drawing.Size(45, 37);
            this.BtnCariArama.TabIndex = 5;
            this.BtnCariArama.UseVisualStyleBackColor = true;
            this.BtnCariArama.Click += new System.EventHandler(this.BtnCariArama_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(433, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(186, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Tahsilat/Ödeme Açıklama";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(48, 178);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tutar (TL)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(858, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "İşlem Tipi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(433, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cari Unvanı";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(48, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Belge/İşlem Tarihi";
            // 
            // TahsilatOdemeFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 340);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TahsilatOdemeFormu";
            this.Text = "TahsilatOdemeFormu";
            this.Load += new System.EventHandler(this.TahsilatOdemeFormu_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnCariArama;
        private System.Windows.Forms.ComboBox ComboIslemTipi;
        private System.Windows.Forms.DateTimePicker DTBelgeIslemTarihi;
        private System.Windows.Forms.TextBox TxtTahsilatOdemeAciklama;
        private System.Windows.Forms.TextBox TxtTutarTL;
        private System.Windows.Forms.TextBox TxtCariUnvani;
        private System.Windows.Forms.Button BtnKapat;
        private System.Windows.Forms.Button BtnSil;
        private System.Windows.Forms.Button BtnEkleGuncelle;
    }
}