namespace YMH219_ChatApp.Istemci
{
    partial class IstemciFormu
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
            this.pnlBaglanti = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnKes = new System.Windows.Forms.Button();
            this.btnBaglan = new System.Windows.Forms.Button();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.nudPort = new System.Windows.Forms.NumericUpDown();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtSunucu = new System.Windows.Forms.TextBox();
            this.lblSunucu = new System.Windows.Forms.Label();
            this.pnlKisiler = new System.Windows.Forms.Panel();
            this.lstKullanicilar = new YMH219_ChatApp.Istemci.KullaniciListesiKutusu();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.lblCevrimici = new System.Windows.Forms.Label();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.btnGecmisiKaydet = new System.Windows.Forms.Button();
            this.btnGonder = new System.Windows.Forms.Button();
            this.txtMesaj = new System.Windows.Forms.TextBox();
            this.lblAlici = new System.Windows.Forms.Label();
            this.mesajAkisi = new YMH219_ChatApp.Istemci.MesajAkisi();
            this.pnlBaglanti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).BeginInit();
            this.pnlKisiler.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBaglanti
            //
            this.pnlBaglanti.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(53)))), ((int)(((byte)(147)))));
            this.pnlBaglanti.Controls.Add(this.lblDurum);
            this.pnlBaglanti.Controls.Add(this.btnKes);
            this.pnlBaglanti.Controls.Add(this.btnBaglan);
            this.pnlBaglanti.Controls.Add(this.txtKullaniciAdi);
            this.pnlBaglanti.Controls.Add(this.lblKullaniciAdi);
            this.pnlBaglanti.Controls.Add(this.nudPort);
            this.pnlBaglanti.Controls.Add(this.lblPort);
            this.pnlBaglanti.Controls.Add(this.txtSunucu);
            this.pnlBaglanti.Controls.Add(this.lblSunucu);
            this.pnlBaglanti.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaglanti.Location = new System.Drawing.Point(0, 0);
            this.pnlBaglanti.Name = "pnlBaglanti";
            this.pnlBaglanti.Size = new System.Drawing.Size(900, 62);
            this.pnlBaglanti.TabIndex = 0;
            //
            // lblDurum
            //
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDurum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(706, 22);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(180, 30);
            this.lblDurum.TabIndex = 8;
            this.lblDurum.Text = "BAĞLI DEĞİL";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnKes
            //
            this.btnKes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(57)))), ((int)(((byte)(53)))));
            this.btnKes.Enabled = false;
            this.btnKes.FlatAppearance.BorderSize = 0;
            this.btnKes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKes.ForeColor = System.Drawing.Color.White;
            this.btnKes.Location = new System.Drawing.Point(496, 22);
            this.btnKes.Name = "btnKes";
            this.btnKes.Size = new System.Drawing.Size(124, 30);
            this.btnKes.TabIndex = 7;
            this.btnKes.Text = "Bağlantıyı Kes";
            this.btnKes.UseVisualStyleBackColor = false;
            this.btnKes.Click += new System.EventHandler(this.btnKes_Click);
            //
            // btnBaglan
            //
            this.btnBaglan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnBaglan.FlatAppearance.BorderSize = 0;
            this.btnBaglan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaglan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBaglan.ForeColor = System.Drawing.Color.White;
            this.btnBaglan.Location = new System.Drawing.Point(400, 22);
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Size = new System.Drawing.Size(90, 30);
            this.btnBaglan.TabIndex = 6;
            this.btnBaglan.Text = "Bağlan";
            this.btnBaglan.UseVisualStyleBackColor = false;
            this.btnBaglan.Click += new System.EventHandler(this.btnBaglan_Click);
            //
            // txtKullaniciAdi
            //
            this.txtKullaniciAdi.Location = new System.Drawing.Point(240, 26);
            this.txtKullaniciAdi.MaxLength = 20;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(150, 23);
            this.txtKullaniciAdi.TabIndex = 5;
            this.txtKullaniciAdi.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKullaniciAdi_KeyDown);
            //
            // lblKullaniciAdi
            //
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(202)))), ((int)(((byte)(233)))));
            this.lblKullaniciAdi.Location = new System.Drawing.Point(240, 7);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(70, 13);
            this.lblKullaniciAdi.TabIndex = 4;
            this.lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // nudPort
            //
            this.nudPort.Location = new System.Drawing.Point(160, 26);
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
            this.nudPort.Size = new System.Drawing.Size(72, 23);
            this.nudPort.TabIndex = 3;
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
            this.lblPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(202)))), ((int)(((byte)(233)))));
            this.lblPort.Location = new System.Drawing.Point(160, 7);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(28, 13);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Port";
            //
            // txtSunucu
            //
            this.txtSunucu.Location = new System.Drawing.Point(12, 26);
            this.txtSunucu.Name = "txtSunucu";
            this.txtSunucu.Size = new System.Drawing.Size(140, 23);
            this.txtSunucu.TabIndex = 1;
            this.txtSunucu.Text = "127.0.0.1";
            //
            // lblSunucu
            //
            this.lblSunucu.AutoSize = true;
            this.lblSunucu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSunucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(202)))), ((int)(((byte)(233)))));
            this.lblSunucu.Location = new System.Drawing.Point(12, 7);
            this.lblSunucu.Name = "lblSunucu";
            this.lblSunucu.Size = new System.Drawing.Size(77, 13);
            this.lblSunucu.TabIndex = 0;
            this.lblSunucu.Text = "Sunucu adresi";
            //
            // pnlKisiler
            //
            this.pnlKisiler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlKisiler.Controls.Add(this.lstKullanicilar);
            this.pnlKisiler.Controls.Add(this.lblIpucu);
            this.pnlKisiler.Controls.Add(this.lblCevrimici);
            this.pnlKisiler.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlKisiler.Location = new System.Drawing.Point(680, 62);
            this.pnlKisiler.Name = "pnlKisiler";
            this.pnlKisiler.Padding = new System.Windows.Forms.Padding(8);
            this.pnlKisiler.Size = new System.Drawing.Size(220, 538);
            this.pnlKisiler.TabIndex = 2;
            //
            // lstKullanicilar
            //
            this.lstKullanicilar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.lstKullanicilar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstKullanicilar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstKullanicilar.Location = new System.Drawing.Point(8, 36);
            this.lstKullanicilar.Name = "lstKullanicilar";
            this.lstKullanicilar.Size = new System.Drawing.Size(204, 444);
            this.lstKullanicilar.TabIndex = 1;
            this.lstKullanicilar.SelectedIndexChanged += new System.EventHandler(this.lstKullanicilar_SelectedIndexChanged);
            //
            // lblIpucu
            //
            this.lblIpucu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblIpucu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.lblIpucu.Location = new System.Drawing.Point(8, 480);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(204, 50);
            this.lblIpucu.TabIndex = 2;
            this.lblIpucu.Text = "Özel mesaj için listeden bir kişi seçin. Herkese yazmak için \"Herkes\"i seçin.";
            //
            // lblCevrimici
            //
            this.lblCevrimici.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCevrimici.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCevrimici.Location = new System.Drawing.Point(8, 8);
            this.lblCevrimici.Name = "lblCevrimici";
            this.lblCevrimici.Size = new System.Drawing.Size(204, 28);
            this.lblCevrimici.TabIndex = 0;
            this.lblCevrimici.Text = "Çevrimiçi";
            //
            // pnlAlt
            //
            this.pnlAlt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.pnlAlt.Controls.Add(this.btnGecmisiKaydet);
            this.pnlAlt.Controls.Add(this.btnGonder);
            this.pnlAlt.Controls.Add(this.txtMesaj);
            this.pnlAlt.Controls.Add(this.lblAlici);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 540);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(680, 60);
            this.pnlAlt.TabIndex = 1;
            //
            // btnGecmisiKaydet
            //
            this.btnGecmisiKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGecmisiKaydet.Location = new System.Drawing.Point(552, 20);
            this.btnGecmisiKaydet.Name = "btnGecmisiKaydet";
            this.btnGecmisiKaydet.Size = new System.Drawing.Size(116, 30);
            this.btnGecmisiKaydet.TabIndex = 3;
            this.btnGecmisiKaydet.Text = "Geçmişi Kaydet";
            this.btnGecmisiKaydet.UseVisualStyleBackColor = true;
            this.btnGecmisiKaydet.Click += new System.EventHandler(this.btnGecmisiKaydet_Click);
            //
            // btnGonder
            //
            this.btnGonder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGonder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(73)))), ((int)(((byte)(171)))));
            this.btnGonder.Enabled = false;
            this.btnGonder.FlatAppearance.BorderSize = 0;
            this.btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGonder.ForeColor = System.Drawing.Color.White;
            this.btnGonder.Location = new System.Drawing.Point(454, 20);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(92, 30);
            this.btnGonder.TabIndex = 2;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            //
            // txtMesaj
            //
            this.txtMesaj.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMesaj.Enabled = false;
            this.txtMesaj.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMesaj.Location = new System.Drawing.Point(12, 23);
            this.txtMesaj.MaxLength = 1000;
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Size = new System.Drawing.Size(434, 25);
            this.txtMesaj.TabIndex = 1;
            this.txtMesaj.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMesaj_KeyDown);
            //
            // lblAlici
            //
            this.lblAlici.AutoSize = true;
            this.lblAlici.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblAlici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(73)))), ((int)(((byte)(171)))));
            this.lblAlici.Location = new System.Drawing.Point(12, 5);
            this.lblAlici.Name = "lblAlici";
            this.lblAlici.Size = new System.Drawing.Size(78, 13);
            this.lblAlici.TabIndex = 0;
            this.lblAlici.Text = "Alıcı: Herkes";
            //
            // mesajAkisi
            //
            this.mesajAkisi.BackColor = System.Drawing.Color.White;
            this.mesajAkisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mesajAkisi.Location = new System.Drawing.Point(0, 62);
            this.mesajAkisi.Name = "mesajAkisi";
            this.mesajAkisi.Size = new System.Drawing.Size(680, 478);
            this.mesajAkisi.TabIndex = 3;
            //
            // IstemciFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.mesajAkisi);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlKisiler);
            this.Controls.Add(this.pnlBaglanti);
            this.MinimumSize = new System.Drawing.Size(780, 460);
            this.Name = "IstemciFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sohbet İstemcisi - YMH219";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IstemciFormu_FormClosing);
            this.Load += new System.EventHandler(this.IstemciFormu_Load);
            this.pnlBaglanti.ResumeLayout(false);
            this.pnlBaglanti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).EndInit();
            this.pnlKisiler.ResumeLayout(false);
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBaglanti;
        private System.Windows.Forms.Label lblSunucu;
        private System.Windows.Forms.TextBox txtSunucu;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown nudPort;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Button btnKes;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Panel pnlKisiler;
        private System.Windows.Forms.Label lblCevrimici;
        private YMH219_ChatApp.Istemci.KullaniciListesiKutusu lstKullanicilar;
        private System.Windows.Forms.Label lblIpucu;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Label lblAlici;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Button btnGecmisiKaydet;
        private YMH219_ChatApp.Istemci.MesajAkisi mesajAkisi;
    }
}
