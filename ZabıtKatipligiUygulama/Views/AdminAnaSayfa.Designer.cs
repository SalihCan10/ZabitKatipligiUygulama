namespace ZabıtKatipligiUygulama.Views
{
    partial class AdminAnaSayfa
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.metinlerAramatxt = new System.Windows.Forms.TextBox();
            this.dgvMetinler = new System.Windows.Forms.DataGridView();
            this.metinGuncelleButon = new System.Windows.Forms.Button();
            this.metinSilButon = new System.Windows.Forms.Button();
            this.metinEkleButon = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.aramatxt = new System.Windows.Forms.TextBox();
            this.kullaniciGuncelleButon = new System.Windows.Forms.Button();
            this.kullaniciSilButon = new System.Windows.Forms.Button();
            this.kullaniciEkleButon = new System.Windows.Forms.Button();
            this.dgvKullanicilar = new System.Windows.Forms.DataGridView();
            this.ResimCol = new System.Windows.Forms.DataGridViewImageColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AdSoyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Eposta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sifre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ResimYol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adminCıkısButon = new System.Windows.Forms.Button();
            this.adminSiralamaButon = new System.Windows.Forms.Button();
            this.mySqlDataAdapter1 = new MySql.Data.MySqlClient.MySqlDataAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMetinler)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::ZabıtKatipligiUygulama.Gorseller.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(18, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(116, 108);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(839, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(178, 55);
            this.label5.TabIndex = 2;
            this.label5.Text = "MİZAN";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(131, 208);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1537, 706);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Transparent;
            this.tabPage1.Controls.Add(this.metinlerAramatxt);
            this.tabPage1.Controls.Add(this.dgvMetinler);
            this.tabPage1.Controls.Add(this.metinGuncelleButon);
            this.tabPage1.Controls.Add(this.metinSilButon);
            this.tabPage1.Controls.Add(this.metinEkleButon);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1529, 680);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Metinler";
            // 
            // metinlerAramatxt
            // 
            this.metinlerAramatxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.metinlerAramatxt.Location = new System.Drawing.Point(554, 9);
            this.metinlerAramatxt.Name = "metinlerAramatxt";
            this.metinlerAramatxt.Size = new System.Drawing.Size(533, 49);
            this.metinlerAramatxt.TabIndex = 10;
            this.metinlerAramatxt.TextChanged += new System.EventHandler(this.metinlerAramatxt_TextChanged);
            // 
            // dgvMetinler
            // 
            this.dgvMetinler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMetinler.Location = new System.Drawing.Point(31, 67);
            this.dgvMetinler.Name = "dgvMetinler";
            this.dgvMetinler.Size = new System.Drawing.Size(1456, 540);
            this.dgvMetinler.TabIndex = 9;
            // 
            // metinGuncelleButon
            // 
            this.metinGuncelleButon.Location = new System.Drawing.Point(326, 621);
            this.metinGuncelleButon.Name = "metinGuncelleButon";
            this.metinGuncelleButon.Size = new System.Drawing.Size(107, 47);
            this.metinGuncelleButon.TabIndex = 8;
            this.metinGuncelleButon.Text = "Güncelle";
            this.metinGuncelleButon.UseVisualStyleBackColor = true;
            this.metinGuncelleButon.Click += new System.EventHandler(this.metinGuncelleButon_Click);
            // 
            // metinSilButon
            // 
            this.metinSilButon.Location = new System.Drawing.Point(177, 621);
            this.metinSilButon.Name = "metinSilButon";
            this.metinSilButon.Size = new System.Drawing.Size(107, 47);
            this.metinSilButon.TabIndex = 7;
            this.metinSilButon.Text = "Sil";
            this.metinSilButon.UseVisualStyleBackColor = true;
            this.metinSilButon.Click += new System.EventHandler(this.metinSilButon_Click);
            // 
            // metinEkleButon
            // 
            this.metinEkleButon.Location = new System.Drawing.Point(31, 621);
            this.metinEkleButon.Name = "metinEkleButon";
            this.metinEkleButon.Size = new System.Drawing.Size(107, 47);
            this.metinEkleButon.TabIndex = 6;
            this.metinEkleButon.Text = "Ekle";
            this.metinEkleButon.UseVisualStyleBackColor = true;
            this.metinEkleButon.Click += new System.EventHandler(this.metinEkleButon_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.aramatxt);
            this.tabPage2.Controls.Add(this.kullaniciGuncelleButon);
            this.tabPage2.Controls.Add(this.kullaniciSilButon);
            this.tabPage2.Controls.Add(this.kullaniciEkleButon);
            this.tabPage2.Controls.Add(this.dgvKullanicilar);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1529, 680);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Kullanıcı";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // aramatxt
            // 
            this.aramatxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.aramatxt.Location = new System.Drawing.Point(554, 9);
            this.aramatxt.Name = "aramatxt";
            this.aramatxt.Size = new System.Drawing.Size(533, 49);
            this.aramatxt.TabIndex = 4;
            this.aramatxt.TextChanged += new System.EventHandler(this.aramatxt_TextChanged);
            // 
            // kullaniciGuncelleButon
            // 
            this.kullaniciGuncelleButon.Location = new System.Drawing.Point(326, 621);
            this.kullaniciGuncelleButon.Name = "kullaniciGuncelleButon";
            this.kullaniciGuncelleButon.Size = new System.Drawing.Size(107, 47);
            this.kullaniciGuncelleButon.TabIndex = 3;
            this.kullaniciGuncelleButon.Text = "Güncelle";
            this.kullaniciGuncelleButon.UseVisualStyleBackColor = true;
            this.kullaniciGuncelleButon.Click += new System.EventHandler(this.kullaniciGuncelleButon_Click);
            // 
            // kullaniciSilButon
            // 
            this.kullaniciSilButon.Location = new System.Drawing.Point(177, 621);
            this.kullaniciSilButon.Name = "kullaniciSilButon";
            this.kullaniciSilButon.Size = new System.Drawing.Size(107, 47);
            this.kullaniciSilButon.TabIndex = 2;
            this.kullaniciSilButon.Text = "Sil";
            this.kullaniciSilButon.UseVisualStyleBackColor = true;
            this.kullaniciSilButon.Click += new System.EventHandler(this.kullaniciSilButon_Click);
            // 
            // kullaniciEkleButon
            // 
            this.kullaniciEkleButon.Location = new System.Drawing.Point(31, 621);
            this.kullaniciEkleButon.Name = "kullaniciEkleButon";
            this.kullaniciEkleButon.Size = new System.Drawing.Size(107, 47);
            this.kullaniciEkleButon.TabIndex = 1;
            this.kullaniciEkleButon.Text = "Ekle";
            this.kullaniciEkleButon.UseVisualStyleBackColor = true;
            this.kullaniciEkleButon.Click += new System.EventHandler(this.kullaniciEkleButon_Click);
            // 
            // dgvKullanicilar
            // 
            this.dgvKullanicilar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKullanicilar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ResimCol,
            this.ID,
            this.AdSoyad,
            this.Eposta,
            this.Sifre,
            this.Rol,
            this.ResimYol});
            this.dgvKullanicilar.Location = new System.Drawing.Point(31, 67);
            this.dgvKullanicilar.Name = "dgvKullanicilar";
            this.dgvKullanicilar.Size = new System.Drawing.Size(1456, 540);
            this.dgvKullanicilar.TabIndex = 0;
            this.dgvKullanicilar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKullanicilar_CellClick);
            // 
            // ResimCol
            // 
            this.ResimCol.DataPropertyName = "Profil";
            this.ResimCol.HeaderText = "Profil";
            this.ResimCol.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.ResimCol.Name = "ResimCol";
            this.ResimCol.Width = 250;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Width = 250;
            // 
            // AdSoyad
            // 
            this.AdSoyad.DataPropertyName = "AdSoyad";
            this.AdSoyad.HeaderText = "AdSoyad";
            this.AdSoyad.Name = "AdSoyad";
            this.AdSoyad.Width = 250;
            // 
            // Eposta
            // 
            this.Eposta.DataPropertyName = "EPosta";
            this.Eposta.HeaderText = "E-Posta";
            this.Eposta.Name = "Eposta";
            this.Eposta.Width = 250;
            // 
            // Sifre
            // 
            this.Sifre.DataPropertyName = "Sifre";
            this.Sifre.HeaderText = "Şifre";
            this.Sifre.Name = "Sifre";
            this.Sifre.Width = 250;
            // 
            // Rol
            // 
            this.Rol.DataPropertyName = "Rol";
            this.Rol.HeaderText = "Rol";
            this.Rol.Name = "Rol";
            this.Rol.Width = 150;
            // 
            // ResimYol
            // 
            this.ResimYol.DataPropertyName = "ResimYol";
            this.ResimYol.HeaderText = "";
            this.ResimYol.Name = "ResimYol";
            this.ResimYol.Visible = false;
            this.ResimYol.Width = 150;
            // 
            // adminCıkısButon
            // 
            this.adminCıkısButon.Location = new System.Drawing.Point(1750, 960);
            this.adminCıkısButon.Name = "adminCıkısButon";
            this.adminCıkısButon.Size = new System.Drawing.Size(107, 47);
            this.adminCıkısButon.TabIndex = 4;
            this.adminCıkısButon.Text = "Çıkış Yap";
            this.adminCıkısButon.UseVisualStyleBackColor = true;
            this.adminCıkısButon.Click += new System.EventHandler(this.adminCıkısButon_Click);
            // 
            // adminSiralamaButon
            // 
            this.adminSiralamaButon.Location = new System.Drawing.Point(47, 960);
            this.adminSiralamaButon.Name = "adminSiralamaButon";
            this.adminSiralamaButon.Size = new System.Drawing.Size(107, 47);
            this.adminSiralamaButon.TabIndex = 5;
            this.adminSiralamaButon.Text = "Sıralama";
            this.adminSiralamaButon.UseVisualStyleBackColor = true;
            // 
            // mySqlDataAdapter1
            // 
            this.mySqlDataAdapter1.DeleteCommand = null;
            this.mySqlDataAdapter1.InsertCommand = null;
            this.mySqlDataAdapter1.SelectCommand = null;
            this.mySqlDataAdapter1.UpdateCommand = null;
            // 
            // AdminAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ZabıtKatipligiUygulama.Gorseller.adminsayfa;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1904, 1061);
            this.Controls.Add(this.adminSiralamaButon);
            this.Controls.Add(this.adminCıkısButon);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pictureBox1);
            this.Name = "AdminAnaSayfa";
            this.Text = "AdminAnaSayfa";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMetinler)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button metinGuncelleButon;
        private System.Windows.Forms.Button metinSilButon;
        private System.Windows.Forms.Button metinEkleButon;
        private System.Windows.Forms.Button adminCıkısButon;
        private System.Windows.Forms.Button adminSiralamaButon;
        private System.Windows.Forms.DataGridView dgvKullanicilar;
        private System.Windows.Forms.Button kullaniciGuncelleButon;
        private System.Windows.Forms.Button kullaniciSilButon;
        private System.Windows.Forms.Button kullaniciEkleButon;
        private System.Windows.Forms.DataGridViewImageColumn ResimCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn AdSoyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Eposta;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sifre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rol;
        private System.Windows.Forms.DataGridViewTextBoxColumn ResimYol;
        private System.Windows.Forms.TextBox aramatxt;
        private System.Windows.Forms.DataGridView dgvMetinler;
        private System.Windows.Forms.TextBox metinlerAramatxt;
        private MySql.Data.MySqlClient.MySqlDataAdapter mySqlDataAdapter1;
    }
}