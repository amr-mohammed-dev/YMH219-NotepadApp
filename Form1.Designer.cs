namespace YMH219_NotepadApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstNotlar = new ListBox();
            txtBaslik = new TextBox();
            rtbIcerik = new RichTextBox();
            btnEkle = new Button();
            btnDuzenle = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            SuspendLayout();
            // 
            // lstNotlar
            // 
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(1, 1);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(150, 784);
            lstNotlar.TabIndex = 0;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(144, 1);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(524, 27);
            txtBaslik.TabIndex = 1;
            txtBaslik.TextChanged += txtBaslik_TextChanged;
            // 
            // rtbIcerik
            // 
            rtbIcerik.Location = new Point(144, 24);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(524, 761);
            rtbIcerik.TabIndex = 2;
            rtbIcerik.Text = "";
            rtbIcerik.TextChanged += rtbIcerik_TextChanged;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(499, 793);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(169, 41);
            btnEkle.TabIndex = 3;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(348, 793);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(155, 41);
            btnDuzenle.TabIndex = 4;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.UseVisualStyleBackColor = true;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(1, 793);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(117, 41);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(115, 793);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(236, 41);
            btnDisaAktar.TabIndex = 6;
            btnDisaAktar.Text = "TXT Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 834);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnDuzenle);
            Controls.Add(btnEkle);
            Controls.Add(rtbIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lstNotlar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstNotlar;
        private TextBox txtBaslik;
        private RichTextBox rtbIcerik;
        private Button btnEkle;
        private Button btnDuzenle;
        private Button btnSil;
        private Button btnDisaAktar;
    }
}
