using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZabıtKatipligiUygulama.Controllers;
using ZabıtKatipligiUygulama.Models;

namespace ZabıtKatipligiUygulama.Views
{
    public partial class GirisSayfasi : Form
    {
        public GirisSayfasi()
        {
            InitializeComponent();
        }

        private void girisSayfagirisBtn_Click(object sender, EventArgs e)
        {
            string mail = txtEposta.Text.Trim();
            string pass = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Bütün bilgileri eksiksiz giriniz!");
                return;
            }

            if (!mail.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Lütfen geçerli bir Gmail adresi giriniz!");
                return;
            }

            if (pass.Length < 8)
            {
                MessageBox.Show("Şifreniz en az 8 karakter olmalı!");
                return;
            }

            bool harfVarMi = pass.Any(char.IsLetter);
            bool sayiVarMi = pass.Any(char.IsDigit);

            if (!harfVarMi || !sayiVarMi)
            {
                MessageBox.Show("Şifre sadece hem sayi hemde harf olmamalıdır!");
                return;
            }

            GirisController controller = new GirisController();
            Kullanici girisYapan = controller.GirisYap(mail, pass);

            if (girisYapan != null)
            {
                if (girisYapan.Rol == "admin")
                {
                    AdminAnaSayfa adminForm = new AdminAnaSayfa();
                    adminForm.Show();
                }
                else
                {
                    KullaniciAnaSayfa userForm = new KullaniciAnaSayfa(girisYapan.ID);
                    userForm.Show();
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("E-posta veya şifre hatalı!");
            }
        }

        private void lblKayitol_Click(object sender, EventArgs e)
        {
            KayitSayfasi kayitForm = new KayitSayfasi();
            kayitForm.Show();
            this.Hide();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}