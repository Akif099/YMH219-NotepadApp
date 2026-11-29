namespace NotepadApp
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
            lblNotlar = new Label();
            lstNotlar = new ListBox();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblIcerik = new Label();
            txtIcerik = new TextBox();
            lblTarih = new Label();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            lblDurum = new Label();
            SuspendLayout();
            //
            // lblNotlar
            //
            lblNotlar.AutoSize = true;
            lblNotlar.Location = new Point(12, 12);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Size = new Size(41, 15);
            lblNotlar.TabIndex = 0;
            lblNotlar.Text = "Notlar";
            //
            // lstNotlar
            //
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(12, 32);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(250, 469);
            lstNotlar.TabIndex = 1;
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(280, 12);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(38, 15);
            lblBaslik.TabIndex = 2;
            lblBaslik.Text = "Başlık";
            //
            // txtBaslik
            //
            txtBaslik.Location = new Point(280, 32);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(590, 23);
            txtBaslik.TabIndex = 3;
            //
            // lblIcerik
            //
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(280, 66);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Size = new Size(37, 15);
            lblIcerik.TabIndex = 4;
            lblIcerik.Text = "İçerik";
            //
            // txtIcerik
            //
            txtIcerik.Location = new Point(280, 86);
            txtIcerik.Multiline = true;
            txtIcerik.Name = "txtIcerik";
            txtIcerik.ScrollBars = ScrollBars.Vertical;
            txtIcerik.Size = new Size(590, 340);
            txtIcerik.TabIndex = 5;
            //
            // lblTarih
            //
            lblTarih.Location = new Point(280, 432);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(590, 20);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "Yeni not";
            //
            // btnYeni
            //
            btnYeni.Location = new Point(280, 462);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 36);
            btnYeni.TabIndex = 7;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = true;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(400, 462);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 36);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            //
            // btnSil
            //
            btnSil.Location = new Point(520, 462);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 36);
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            //
            // btnDisaAktar
            //
            btnDisaAktar.Location = new Point(640, 462);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(130, 36);
            btnDisaAktar.TabIndex = 10;
            btnDisaAktar.Text = ".txt Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            //
            // lblDurum
            //
            lblDurum.Location = new Point(12, 512);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(858, 20);
            lblDurum.TabIndex = 11;
            lblDurum.Text = "Hazır";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 541);
            Controls.Add(lblDurum);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnYeni);
            Controls.Add(lblTarih);
            Controls.Add(txtIcerik);
            Controls.Add(lblIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(lstNotlar);
            Controls.Add(lblNotlar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNotlar;
        private ListBox lstNotlar;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblIcerik;
        private TextBox txtIcerik;
        private Label lblTarih;
        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnDisaAktar;
        private Label lblDurum;
    }
}
