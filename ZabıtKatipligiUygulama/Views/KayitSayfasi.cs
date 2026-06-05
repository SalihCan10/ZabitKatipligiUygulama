using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZabıtKatipligiUygulama.Controllers;
using ZabıtKatipligiUygulama.Models;

namespace ZabıtKatipligiUygulama.Views
{
    public partial class KayitSayfasi : Form
    {
        string secilenResimYolu = "";
        string kaydedilecekDosyaAdi = "resimikon";

        public KayitSayfasi()
        {
            InitializeComponent();
        }

        private void btnKayitol_Click(object sender, EventArgs e)
        {
            string mail = txtEposta.Text.Trim();
            string pass = txtSifre.Text;
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) ||
                string.IsNullOrWhiteSpace(mail) || string.IsNullOrWhiteSpace(pass))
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
                MessageBox.Show("Şifre hem sayı hem de harf içermelidir!");
                return;
            }

            string nihaiResimYolu = "resimikon";

            if (!string.IsNullOrEmpty(secilenResimYolu))
            {
                try
                {
                    string klasorYolu = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(klasorYolu))
                        Directory.CreateDirectory(klasorYolu);

                    string hedefYol = Path.Combine(klasorYolu, kaydedilecekDosyaAdi);
                    File.Copy(secilenResimYolu, hedefYol, true);

                    nihaiResimYolu = kaydedilecekDosyaAdi;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Resim kopyalanırken bir hata oluştu!");
                    nihaiResimYolu = "resimikon";
                }
            }

            string tamAd = ad + " " + soyad;

            Kullanici yeniKullanici = new Kullanici()
            {
                AdSoyad = tamAd,
                Eposta = mail,
                Sifre = pass,
                Rekor = 0,
                Rol = "kullanici",
                ResimYol = nihaiResimYolu
            };

            KayitController controller = new KayitController();
            bool sonuc = controller.KullaniciKaydet(yeniKullanici);

            if (sonuc)
            {
                MessageBox.Show("Kaydınız başarıyla oluşturuldu!");
                GirisSayfasi giris = new GirisSayfasi();
                giris.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kayıt oluşturulurken veritabanı hatası meydana geldi.");
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGeridon_Click(object sender, EventArgs e)
        {
            GirisSayfasi giris = new GirisSayfasi();
            giris.Show();
            this.Hide();
        }

        private void profilResmipb_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                ofd.Title = "Profil Resmi Seçiniz";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    profilResmipb.Image = Image.FromFile(ofd.FileName);
                    secilenResimYolu = ofd.FileName;
                    kaydedilecekDosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(ofd.FileName);
                }
            }
        }
    }
}
