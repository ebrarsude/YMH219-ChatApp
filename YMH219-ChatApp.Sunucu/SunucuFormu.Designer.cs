namespace YMH219_ChatApp.Sunucu
{
    partial class SunucuFormu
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
            this.components = new System.ComponentModel.Container();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.btnBaslat = new System.Windows.Forms.Button();
            this.nudPort = new System.Windows.Forms.NumericUpDown();
            this.lblPort = new System.Windows.Forms.Label();
            this.cmbAdres = new System.Windows.Forms.ComboBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlBilgi = new System.Windows.Forms.Panel();
            this.lblIstatistik = new System.Windows.Forms.Label();
            this.lblIpAdresleri = new System.Windows.Forms.Label();
            this.splitAna = new System.Windows.Forms.SplitContainer();
            this.lvIstemciler = new System.Windows.Forms.ListView();
            this.chKullanici = new System.Windows.Forms.ColumnHeader();
            this.chAdres = new System.Windows.Forms.ColumnHeader();
            this.chBaglanma = new System.Windows.Forms.ColumnHeader();
            this.chMesaj = new System.Windows.Forms.ColumnHeader();
            this.btnCikar = new System.Windows.Forms.Button();
            this.lblIstemcilerBaslik = new System.Windows.Forms.Label();
            this.rtbGunluk = new System.Windows.Forms.RichTextBox();
            this.pnlDuyuru = new System.Windows.Forms.Panel();
            this.btnDuyuru = new System.Windows.Forms.Button();
            this.txtDuyuru = new System.Windows.Forms.TextBox();
            this.lblGunlukBaslik = new System.Windows.Forms.Label();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).BeginInit();
            this.pnlBilgi.SuspendLayout();
            this.splitAna.Panel1.SuspendLayout();
            this.splitAna.Panel2.SuspendLayout();
            this.splitAna.SuspendLayout();
            this.pnlDuyuru.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlUst
            //
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));
            this.pnlUst.Controls.Add(this.lblDurum);
            this.pnlUst.Controls.Add(this.btnDurdur);
            this.pnlUst.Controls.Add(this.btnBaslat);
            this.pnlUst.Controls.Add(this.nudPort);
            this.pnlUst.Controls.Add(this.lblPort);
            this.pnlUst.Controls.Add(this.cmbAdres);
            this.pnlUst.Controls.Add(this.lblAdres);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(980, 64);
            this.pnlUst.TabIndex = 0;
            //
            // lblDurum
            //
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDurum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(816, 24);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(150, 30);
            this.lblDurum.TabIndex = 8;
            this.lblDurum.Text = "DURDU";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnDurdur
            //
            this.btnDurdur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(57)))), ((int)(((byte)(53)))));
            this.btnDurdur.Enabled = false;
            this.btnDurdur.FlatAppearance.BorderSize = 0;
            this.btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurdur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDurdur.ForeColor = System.Drawing.Color.White;
            this.btnDurdur.Location = new System.Drawing.Point(690, 24);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(100, 30);
            this.btnDurdur.TabIndex = 7;
            this.btnDurdur.Text = "■  Durdur";
            this.btnDurdur.UseVisualStyleBackColor = false;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            //
            // btnBaslat
            //
            this.btnBaslat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnBaslat.FlatAppearance.BorderSize = 0;
            this.btnBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaslat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBaslat.ForeColor = System.Drawing.Color.White;
            this.btnBaslat.Location = new System.Drawing.Point(584, 24);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(100, 30);
            this.btnBaslat.TabIndex = 6;
            this.btnBaslat.Text = "▶  Başlat";
            this.btnBaslat.UseVisualStyleBackColor = false;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            //
            // nudPort
            //
            this.nudPort.Location = new System.Drawing.Point(496, 28);
            this.nudPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nudPort.Minimum = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.nudPort.Name = "nudPort";
            this.nudPort.Size = new System.Drawing.Size(76, 23);
            this.nudPort.TabIndex = 5;
            this.nudPort.Value = new decimal(new int[] {
            5757,
            0,
            0,
            0});
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.lblPort.Location = new System.Drawing.Point(496, 8);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(28, 13);
            this.lblPort.TabIndex = 4;
            this.lblPort.Text = "Port";
            //
            // cmbAdres
            //
            this.cmbAdres.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdres.FormattingEnabled = true;
            this.cmbAdres.Location = new System.Drawing.Point(250, 28);
            this.cmbAdres.Name = "cmbAdres";
            this.cmbAdres.Size = new System.Drawing.Size(236, 23);
            this.cmbAdres.TabIndex = 3;
            this.cmbAdres.SelectedIndexChanged += new System.EventHandler(this.cmbAdres_SelectedIndexChanged);
            //
            // lblAdres
            //
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAdres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.lblAdres.Location = new System.Drawing.Point(250, 8);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(92, 13);
            this.lblAdres.TabIndex = 2;
            this.lblAdres.Text = "Dinlenecek adres";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(16, 38);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(126, 13);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "YMH219 ChatApp · TCP";
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(14, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(181, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "SOHBET SUNUCUSU";
            //
            // pnlBilgi
            //
            this.pnlBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.pnlBilgi.Controls.Add(this.lblIstatistik);
            this.pnlBilgi.Controls.Add(this.lblIpAdresleri);
            this.pnlBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBilgi.Location = new System.Drawing.Point(0, 64);
            this.pnlBilgi.Name = "pnlBilgi";
            this.pnlBilgi.Size = new System.Drawing.Size(980, 30);
            this.pnlBilgi.TabIndex = 1;
            //
            // lblIstatistik
            //
            this.lblIstatistik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIstatistik.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblIstatistik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(77)))), ((int)(((byte)(64)))));
            this.lblIstatistik.Location = new System.Drawing.Point(618, 7);
            this.lblIstatistik.Name = "lblIstatistik";
            this.lblIstatistik.Size = new System.Drawing.Size(350, 17);
            this.lblIstatistik.TabIndex = 1;
            this.lblIstatistik.Text = "Bağlı: 0     Mesaj: 0     Süre: --:--:--";
            this.lblIstatistik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblIpAdresleri
            //
            this.lblIpAdresleri.AutoSize = true;
            this.lblIpAdresleri.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblIpAdresleri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(77)))), ((int)(((byte)(64)))));
            this.lblIpAdresleri.Location = new System.Drawing.Point(12, 8);
            this.lblIpAdresleri.Name = "lblIpAdresleri";
            this.lblIpAdresleri.Size = new System.Drawing.Size(0, 13);
            this.lblIpAdresleri.TabIndex = 0;
            //
            // splitAna
            //
            this.splitAna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(227)))), ((int)(((byte)(231)))));
            this.splitAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitAna.Location = new System.Drawing.Point(0, 94);
            this.splitAna.Name = "splitAna";
            //
            // splitAna.Panel1
            //
            this.splitAna.Panel1.BackColor = System.Drawing.Color.White;
            this.splitAna.Panel1.Controls.Add(this.lvIstemciler);
            this.splitAna.Panel1.Controls.Add(this.btnCikar);
            this.splitAna.Panel1.Controls.Add(this.lblIstemcilerBaslik);
            this.splitAna.Panel1.Padding = new System.Windows.Forms.Padding(10);
            this.splitAna.Panel1MinSize = 300;
            //
            // splitAna.Panel2
            //
            this.splitAna.Panel2.BackColor = System.Drawing.Color.White;
            this.splitAna.Panel2.Controls.Add(this.rtbGunluk);
            this.splitAna.Panel2.Controls.Add(this.pnlDuyuru);
            this.splitAna.Panel2.Controls.Add(this.lblGunlukBaslik);
            this.splitAna.Panel2.Padding = new System.Windows.Forms.Padding(10);
            this.splitAna.Panel2MinSize = 300;
            this.splitAna.Size = new System.Drawing.Size(980, 506);
            this.splitAna.SplitterDistance = 440;
            this.splitAna.SplitterWidth = 6;
            this.splitAna.TabIndex = 2;
            //
            // lvIstemciler
            //
            this.lvIstemciler.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chKullanici,
            this.chAdres,
            this.chBaglanma,
            this.chMesaj});
            this.lvIstemciler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvIstemciler.FullRowSelect = true;
            this.lvIstemciler.HideSelection = false;
            this.lvIstemciler.Location = new System.Drawing.Point(10, 36);
            this.lvIstemciler.MultiSelect = false;
            this.lvIstemciler.Name = "lvIstemciler";
            this.lvIstemciler.Size = new System.Drawing.Size(420, 426);
            this.lvIstemciler.TabIndex = 1;
            this.lvIstemciler.UseCompatibleStateImageBehavior = false;
            this.lvIstemciler.View = System.Windows.Forms.View.Details;
            this.lvIstemciler.SelectedIndexChanged += new System.EventHandler(this.lvIstemciler_SelectedIndexChanged);
            //
            // chKullanici
            //
            this.chKullanici.Text = "Kullanıcı";
            this.chKullanici.Width = 110;
            //
            // chAdres
            //
            this.chAdres.Text = "Adres";
            this.chAdres.Width = 150;
            //
            // chBaglanma
            //
            this.chBaglanma.Text = "Bağlandı";
            this.chBaglanma.Width = 80;
            //
            // chMesaj
            //
            this.chMesaj.Text = "Mesaj";
            this.chMesaj.Width = 60;
            //
            // btnCikar
            //
            this.btnCikar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikar.Enabled = false;
            this.btnCikar.Location = new System.Drawing.Point(10, 462);
            this.btnCikar.Name = "btnCikar";
            this.btnCikar.Size = new System.Drawing.Size(420, 34);
            this.btnCikar.TabIndex = 2;
            this.btnCikar.Text = "Seçili İstemciyi Sohbetten Çıkar";
            this.btnCikar.UseVisualStyleBackColor = true;
            this.btnCikar.Click += new System.EventHandler(this.btnCikar_Click);
            //
            // lblIstemcilerBaslik
            //
            this.lblIstemcilerBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIstemcilerBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIstemcilerBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblIstemcilerBaslik.Name = "lblIstemcilerBaslik";
            this.lblIstemcilerBaslik.Size = new System.Drawing.Size(420, 26);
            this.lblIstemcilerBaslik.TabIndex = 0;
            this.lblIstemcilerBaslik.Text = "Bağlı İstemciler";
            //
            // rtbGunluk
            //
            this.rtbGunluk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.rtbGunluk.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbGunluk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbGunluk.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.rtbGunluk.Location = new System.Drawing.Point(10, 36);
            this.rtbGunluk.Name = "rtbGunluk";
            this.rtbGunluk.ReadOnly = true;
            this.rtbGunluk.Size = new System.Drawing.Size(514, 420);
            this.rtbGunluk.TabIndex = 1;
            this.rtbGunluk.Text = "";
            //
            // pnlDuyuru
            //
            this.pnlDuyuru.Controls.Add(this.btnDuyuru);
            this.pnlDuyuru.Controls.Add(this.txtDuyuru);
            this.pnlDuyuru.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuyuru.Location = new System.Drawing.Point(10, 456);
            this.pnlDuyuru.Name = "pnlDuyuru";
            this.pnlDuyuru.Size = new System.Drawing.Size(514, 40);
            this.pnlDuyuru.TabIndex = 2;
            //
            // btnDuyuru
            //
            this.btnDuyuru.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDuyuru.Enabled = false;
            this.btnDuyuru.Location = new System.Drawing.Point(384, 7);
            this.btnDuyuru.Name = "btnDuyuru";
            this.btnDuyuru.Size = new System.Drawing.Size(130, 28);
            this.btnDuyuru.TabIndex = 1;
            this.btnDuyuru.Text = "Duyuru Gönder";
            this.btnDuyuru.UseVisualStyleBackColor = true;
            this.btnDuyuru.Click += new System.EventHandler(this.btnDuyuru_Click);
            //
            // txtDuyuru
            //
            this.txtDuyuru.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDuyuru.Location = new System.Drawing.Point(0, 9);
            this.txtDuyuru.MaxLength = 300;
            this.txtDuyuru.Name = "txtDuyuru";
            this.txtDuyuru.Size = new System.Drawing.Size(376, 23);
            this.txtDuyuru.TabIndex = 0;
            this.txtDuyuru.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDuyuru_KeyDown);
            //
            // lblGunlukBaslik
            //
            this.lblGunlukBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGunlukBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGunlukBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblGunlukBaslik.Name = "lblGunlukBaslik";
            this.lblGunlukBaslik.Size = new System.Drawing.Size(514, 26);
            this.lblGunlukBaslik.TabIndex = 0;
            this.lblGunlukBaslik.Text = "Sunucu Günlüğü";
            //
            // zamanlayici
            //
            this.zamanlayici.Interval = 1000;
            this.zamanlayici.Tick += new System.EventHandler(this.zamanlayici_Tick);
            //
            // SunucuFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 600);
            this.Controls.Add(this.splitAna);
            this.Controls.Add(this.pnlBilgi);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(840, 480);
            this.Name = "SunucuFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sohbet Sunucusu - YMH219";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SunucuFormu_FormClosing);
            this.Load += new System.EventHandler(this.SunucuFormu_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).EndInit();
            this.pnlBilgi.ResumeLayout(false);
            this.pnlBilgi.PerformLayout();
            this.splitAna.Panel1.ResumeLayout(false);
            this.splitAna.Panel2.ResumeLayout(false);
            this.splitAna.ResumeLayout(false);
            this.pnlDuyuru.ResumeLayout(false);
            this.pnlDuyuru.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.ComboBox cmbAdres;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown nudPort;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Panel pnlBilgi;
        private System.Windows.Forms.Label lblIpAdresleri;
        private System.Windows.Forms.Label lblIstatistik;
        private System.Windows.Forms.SplitContainer splitAna;
        private System.Windows.Forms.Label lblIstemcilerBaslik;
        private System.Windows.Forms.ListView lvIstemciler;
        private System.Windows.Forms.ColumnHeader chKullanici;
        private System.Windows.Forms.ColumnHeader chAdres;
        private System.Windows.Forms.ColumnHeader chBaglanma;
        private System.Windows.Forms.ColumnHeader chMesaj;
        private System.Windows.Forms.Button btnCikar;
        private System.Windows.Forms.Label lblGunlukBaslik;
        private System.Windows.Forms.RichTextBox rtbGunluk;
        private System.Windows.Forms.Panel pnlDuyuru;
        private System.Windows.Forms.TextBox txtDuyuru;
        private System.Windows.Forms.Button btnDuyuru;
        private System.Windows.Forms.Timer zamanlayici;
    }
}
