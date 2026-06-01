namespace OtelOtomasyon
{
    partial class RezervasyonForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RezervasyonForm));
            this.dgv_Rezervasyonlar = new System.Windows.Forms.DataGridView();
            this.grp_Islemler = new System.Windows.Forms.GroupBox();
            this.btn_Ekle = new System.Windows.Forms.Button();
            this.lbl_Oda = new System.Windows.Forms.Label();
            this.lbl_Musteri = new System.Windows.Forms.Label();
            this.cmb_Oda = new System.Windows.Forms.ComboBox();
            this.cmb_Musteri = new System.Windows.Forms.ComboBox();
            this.btn_Listele = new System.Windows.Forms.Button();
            this.btn_Sil = new System.Windows.Forms.Button();
            this.btn_AnaForm = new System.Windows.Forms.Button();
            this.grp_Istatistikler = new System.Windows.Forms.GroupBox();
            this.rb_EnCokTercihEdilen = new System.Windows.Forms.RadioButton();
            this.rb_ToplamRezervasyon = new System.Windows.Forms.RadioButton();
            this.lbl_Sonuc = new System.Windows.Forms.Label();
            this.rb_EnPahaliOda = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Rezervasyonlar)).BeginInit();
            this.grp_Islemler.SuspendLayout();
            this.grp_Istatistikler.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv_Rezervasyonlar
            // 
            this.dgv_Rezervasyonlar.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgv_Rezervasyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Rezervasyonlar.Location = new System.Drawing.Point(12, 12);
            this.dgv_Rezervasyonlar.Name = "dgv_Rezervasyonlar";
            this.dgv_Rezervasyonlar.RowHeadersWidth = 62;
            this.dgv_Rezervasyonlar.RowTemplate.Height = 28;
            this.dgv_Rezervasyonlar.Size = new System.Drawing.Size(774, 176);
            this.dgv_Rezervasyonlar.TabIndex = 0;
            // 
            // grp_Islemler
            // 
            this.grp_Islemler.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grp_Islemler.Controls.Add(this.btn_Ekle);
            this.grp_Islemler.Controls.Add(this.lbl_Oda);
            this.grp_Islemler.Controls.Add(this.lbl_Musteri);
            this.grp_Islemler.Controls.Add(this.cmb_Oda);
            this.grp_Islemler.Controls.Add(this.cmb_Musteri);
            this.grp_Islemler.Location = new System.Drawing.Point(13, 297);
            this.grp_Islemler.Name = "grp_Islemler";
            this.grp_Islemler.Size = new System.Drawing.Size(473, 196);
            this.grp_Islemler.TabIndex = 1;
            this.grp_Islemler.TabStop = false;
            this.grp_Islemler.Text = "REZERVASYON İŞLEMLERİ";
            // 
            // btn_Ekle
            // 
            this.btn_Ekle.Location = new System.Drawing.Point(320, 55);
            this.btn_Ekle.Name = "btn_Ekle";
            this.btn_Ekle.Size = new System.Drawing.Size(116, 39);
            this.btn_Ekle.TabIndex = 6;
            this.btn_Ekle.Text = "EKLE";
            this.btn_Ekle.UseVisualStyleBackColor = true;
            this.btn_Ekle.Click += new System.EventHandler(this.btn_Ekle_Click);
            // 
            // lbl_Oda
            // 
            this.lbl_Oda.AutoSize = true;
            this.lbl_Oda.Location = new System.Drawing.Point(11, 100);
            this.lbl_Oda.Name = "lbl_Oda";
            this.lbl_Oda.Size = new System.Drawing.Size(44, 20);
            this.lbl_Oda.TabIndex = 5;
            this.lbl_Oda.Text = "ODA";
            // 
            // lbl_Musteri
            // 
            this.lbl_Musteri.AutoSize = true;
            this.lbl_Musteri.Location = new System.Drawing.Point(7, 43);
            this.lbl_Musteri.Name = "lbl_Musteri";
            this.lbl_Musteri.Size = new System.Drawing.Size(82, 20);
            this.lbl_Musteri.TabIndex = 4;
            this.lbl_Musteri.Text = "MÜŞTERİ";
            // 
            // cmb_Oda
            // 
            this.cmb_Oda.FormattingEnabled = true;
            this.cmb_Oda.Location = new System.Drawing.Point(125, 92);
            this.cmb_Oda.Name = "cmb_Oda";
            this.cmb_Oda.Size = new System.Drawing.Size(121, 28);
            this.cmb_Oda.TabIndex = 3;
            // 
            // cmb_Musteri
            // 
            this.cmb_Musteri.FormattingEnabled = true;
            this.cmb_Musteri.Location = new System.Drawing.Point(125, 40);
            this.cmb_Musteri.Name = "cmb_Musteri";
            this.cmb_Musteri.Size = new System.Drawing.Size(121, 28);
            this.cmb_Musteri.TabIndex = 2;
            // 
            // btn_Listele
            // 
            this.btn_Listele.Location = new System.Drawing.Point(807, 12);
            this.btn_Listele.Name = "btn_Listele";
            this.btn_Listele.Size = new System.Drawing.Size(98, 32);
            this.btn_Listele.TabIndex = 2;
            this.btn_Listele.Text = "LİSTELE";
            this.btn_Listele.UseVisualStyleBackColor = true;
            // 
            // btn_Sil
            // 
            this.btn_Sil.Location = new System.Drawing.Point(807, 50);
            this.btn_Sil.Name = "btn_Sil";
            this.btn_Sil.Size = new System.Drawing.Size(104, 32);
            this.btn_Sil.TabIndex = 3;
            this.btn_Sil.Text = "SİL";
            this.btn_Sil.UseVisualStyleBackColor = true;
            this.btn_Sil.Click += new System.EventHandler(this.btn_Sil_Click);
            // 
            // btn_AnaForm
            // 
            this.btn_AnaForm.BackColor = System.Drawing.Color.AliceBlue;
            this.btn_AnaForm.Location = new System.Drawing.Point(1103, 3);
            this.btn_AnaForm.Name = "btn_AnaForm";
            this.btn_AnaForm.Size = new System.Drawing.Size(146, 176);
            this.btn_AnaForm.TabIndex = 4;
            this.btn_AnaForm.Text = "ANA FORM";
            this.btn_AnaForm.UseVisualStyleBackColor = false;
            this.btn_AnaForm.Click += new System.EventHandler(this.btn_AnaForm_Click);
            // 
            // grp_Istatistikler
            // 
            this.grp_Istatistikler.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grp_Istatistikler.Controls.Add(this.rb_EnCokTercihEdilen);
            this.grp_Istatistikler.Controls.Add(this.rb_ToplamRezervasyon);
            this.grp_Istatistikler.Controls.Add(this.lbl_Sonuc);
            this.grp_Istatistikler.Controls.Add(this.rb_EnPahaliOda);
            this.grp_Istatistikler.Location = new System.Drawing.Point(557, 297);
            this.grp_Istatistikler.Name = "grp_Istatistikler";
            this.grp_Istatistikler.Size = new System.Drawing.Size(692, 196);
            this.grp_Istatistikler.TabIndex = 5;
            this.grp_Istatistikler.TabStop = false;
            this.grp_Istatistikler.Text = "İSTATİSTİKLER";
            // 
            // rb_EnCokTercihEdilen
            // 
            this.rb_EnCokTercihEdilen.AutoSize = true;
            this.rb_EnCokTercihEdilen.Location = new System.Drawing.Point(21, 145);
            this.rb_EnCokTercihEdilen.Name = "rb_EnCokTercihEdilen";
            this.rb_EnCokTercihEdilen.Size = new System.Drawing.Size(175, 24);
            this.rb_EnCokTercihEdilen.TabIndex = 3;
            this.rb_EnCokTercihEdilen.TabStop = true;
            this.rb_EnCokTercihEdilen.Text = "EN POPÜLER ODA";
            this.rb_EnCokTercihEdilen.UseVisualStyleBackColor = true;
            this.rb_EnCokTercihEdilen.CheckedChanged += new System.EventHandler(this.rb_EnCokTercihEdilen_CheckedChanged);
            // 
            // rb_ToplamRezervasyon
            // 
            this.rb_ToplamRezervasyon.AutoSize = true;
            this.rb_ToplamRezervasyon.Location = new System.Drawing.Point(21, 92);
            this.rb_ToplamRezervasyon.Name = "rb_ToplamRezervasyon";
            this.rb_ToplamRezervasyon.Size = new System.Drawing.Size(225, 24);
            this.rb_ToplamRezervasyon.TabIndex = 2;
            this.rb_ToplamRezervasyon.TabStop = true;
            this.rb_ToplamRezervasyon.Text = "TOPLAM REZERVASYON";
            this.rb_ToplamRezervasyon.UseVisualStyleBackColor = true;
            this.rb_ToplamRezervasyon.CheckedChanged += new System.EventHandler(this.rb_ToplamRezervasyon_CheckedChanged);
            // 
            // lbl_Sonuc
            // 
            this.lbl_Sonuc.AutoSize = true;
            this.lbl_Sonuc.Location = new System.Drawing.Point(255, 48);
            this.lbl_Sonuc.Name = "lbl_Sonuc";
            this.lbl_Sonuc.Size = new System.Drawing.Size(21, 20);
            this.lbl_Sonuc.TabIndex = 1;
            this.lbl_Sonuc.Text = "...";
            // 
            // rb_EnPahaliOda
            // 
            this.rb_EnPahaliOda.AutoSize = true;
            this.rb_EnPahaliOda.Location = new System.Drawing.Point(21, 43);
            this.rb_EnPahaliOda.Name = "rb_EnPahaliOda";
            this.rb_EnPahaliOda.Size = new System.Drawing.Size(157, 24);
            this.rb_EnPahaliOda.TabIndex = 0;
            this.rb_EnPahaliOda.TabStop = true;
            this.rb_EnPahaliOda.Text = "EN PAHALI ODA";
            this.rb_EnPahaliOda.UseVisualStyleBackColor = true;
            this.rb_EnPahaliOda.CheckedChanged += new System.EventHandler(this.rb_EnPahaliOda_CheckedChanged);
            // 
            // RezervasyonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1261, 516);
            this.Controls.Add(this.grp_Istatistikler);
            this.Controls.Add(this.btn_AnaForm);
            this.Controls.Add(this.btn_Sil);
            this.Controls.Add(this.btn_Listele);
            this.Controls.Add(this.grp_Islemler);
            this.Controls.Add(this.dgv_Rezervasyonlar);
            this.Name = "RezervasyonForm";
            this.Text = "RezervasyonForm";
            this.Load += new System.EventHandler(this.RezervasyonForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Rezervasyonlar)).EndInit();
            this.grp_Islemler.ResumeLayout(false);
            this.grp_Islemler.PerformLayout();
            this.grp_Istatistikler.ResumeLayout(false);
            this.grp_Istatistikler.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Rezervasyonlar;
        private System.Windows.Forms.GroupBox grp_Islemler;
        private System.Windows.Forms.ComboBox cmb_Musteri;
        private System.Windows.Forms.ComboBox cmb_Oda;
        private System.Windows.Forms.Button btn_Ekle;
        private System.Windows.Forms.Label lbl_Oda;
        private System.Windows.Forms.Label lbl_Musteri;
        private System.Windows.Forms.Button btn_Listele;
        private System.Windows.Forms.Button btn_Sil;
        private System.Windows.Forms.Button btn_AnaForm;
        private System.Windows.Forms.GroupBox grp_Istatistikler;
        private System.Windows.Forms.Label lbl_Sonuc;
        private System.Windows.Forms.RadioButton rb_EnPahaliOda;
        private System.Windows.Forms.RadioButton rb_EnCokTercihEdilen;
        private System.Windows.Forms.RadioButton rb_ToplamRezervasyon;
    }
}