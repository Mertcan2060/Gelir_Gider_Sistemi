namespace Gelir_Gider_Sistemi
{
    partial class YedekYukleme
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YedekYukleme));
            this.label1 = new System.Windows.Forms.Label();
            this.TxtDosyaYolu = new System.Windows.Forms.TextBox();
            this.BtnSec = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.BtnYukle = new System.Windows.Forms.Button();
            this.BtnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(593, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cari Takip Programı için en son adlığınız yedek dosyasını seçiniz.";
            // 
            // TxtDosyaYolu
            // 
            this.TxtDosyaYolu.Location = new System.Drawing.Point(15, 95);
            this.TxtDosyaYolu.Name = "TxtDosyaYolu";
            this.TxtDosyaYolu.Size = new System.Drawing.Size(546, 22);
            this.TxtDosyaYolu.TabIndex = 1;
            // 
            // BtnSec
            // 
            this.BtnSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnSec.Location = new System.Drawing.Point(567, 91);
            this.BtnSec.Name = "BtnSec";
            this.BtnSec.Size = new System.Drawing.Size(74, 31);
            this.BtnSec.TabIndex = 2;
            this.BtnSec.Text = "Seç";
            this.BtnSec.UseVisualStyleBackColor = true;
            this.BtnSec.Click += new System.EventHandler(this.BtnSec_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(12, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(360, 66);
            this.label2.TabIndex = 3;
            this.label2.Text = "Dikkat: Bu işlemi yaptığınızda seçtiğiniz\r\ndosyadaki bilgiler yüklenecek olup \r\nm" +
    "evcut bilgiler silinecektir.";
            // 
            // BtnYukle
            // 
            this.BtnYukle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnYukle.Location = new System.Drawing.Point(466, 133);
            this.BtnYukle.Name = "BtnYukle";
            this.BtnYukle.Size = new System.Drawing.Size(112, 66);
            this.BtnYukle.TabIndex = 4;
            this.BtnYukle.Text = "Yükle";
            this.BtnYukle.UseVisualStyleBackColor = true;
            this.BtnYukle.Click += new System.EventHandler(this.BtnYukle_Click);
            // 
            // BtnKapat
            // 
            this.BtnKapat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BtnKapat.Location = new System.Drawing.Point(585, 133);
            this.BtnKapat.Name = "BtnKapat";
            this.BtnKapat.Size = new System.Drawing.Size(113, 66);
            this.BtnKapat.TabIndex = 5;
            this.BtnKapat.Text = "Kapat";
            this.BtnKapat.UseVisualStyleBackColor = true;
            this.BtnKapat.Click += new System.EventHandler(this.BtnKapat_Click);
            // 
            // YedekYukleme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 207);
            this.Controls.Add(this.BtnKapat);
            this.Controls.Add(this.BtnYukle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BtnSec);
            this.Controls.Add(this.TxtDosyaYolu);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "YedekYukleme";
            this.Text = "Yedek Yükleme";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TxtDosyaYolu;
        private System.Windows.Forms.Button BtnSec;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BtnYukle;
        private System.Windows.Forms.Button BtnKapat;
    }
}