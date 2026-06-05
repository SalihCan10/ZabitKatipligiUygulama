using Google.Protobuf.WellKnownTypes;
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
    public partial class AdminAnaSayfa : Form
    {
        AdminController adminCtrl = new AdminController();

        public AdminAnaSayfa()
        {
            InitializeComponent();
            dgvKullanicilar.CellFormatting += dgvKullanicilar_CellFormatting;

            KullanicilariYukle();
            MetinleriYukle();
        }

        private void AdminAnaSayfa_Load(object sender, EventArgs e)
        {
            KullanicilariYukle();
            MetinleriYukle();
        }

        public void KullanicilariYukle()
        {
            dgvKullanicilar.AutoGenerateColumns = false;

            var veriListesi = new System.ComponentModel.BindingList<Kullanici>(adminCtrl.TumKullanicilariGetir());

            dgvKullanicilar.DataSource = null;
            dgvKullanicilar.DataSource = veriListesi;

            dgvKullanicilar.AllowUserToAddRows = true;
            dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.RowTemplate.Height = 50;
        }

        private void dgvKullanicilar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvKullanicilar.Columns[e.ColumnIndex].Name == "ResimCol")
            {
                var row = dgvKullanicilar.Rows[e.RowIndex];
                string dosyaAdi = row.Cells["ResimYol"].Value?.ToString();

                if (dosyaAdi == "resimikon" || string.IsNullOrEmpty(dosyaAdi))
                {
                    e.Value = Gorseller.resimikon;
                }
                else
                {
                    string tamYol = Path.Combine(Application.StartupPath, dosyaAdi);

                    if (File.Exists(tamYol))
                        e.Value = Image.FromFile(tamYol);
                    else
                        e.Value = Gorseller.resimikon;
                }
            }
        }

        private void kullaniciEkleButon_Click(object sender, EventArgs e)
        {
            var satir = dgvKullanicilar.CurrentRow;

            if (satir == null || satir.Cells["AdSoyad"].Value == null)
            {
                MessageBox.Show("Lütfen boş satıra bilgileri girip o satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kullanici yeniKullanici = new Kullanici
            {
                AdSoyad = satir.Cells["AdSoyad"].Value?.ToString(),
                Eposta = satir.Cells["Eposta"].Value?.ToString(),
                Sifre = satir.Cells["Sifre"].Value?.ToString(),
                Rol = satir.Cells["Rol"].Value?.ToString() ?? "kullanici",
                Rekor = 0,
                ResimYol = "resimikon"
            };

            if (adminCtrl.KullaniciEkle(yeniKullanici))
            {
                KullanicilariYukle();
            }
        }

        private void kullaniciGuncelleButon_Click(object sender, EventArgs e)
        {
            var satir = dgvKullanicilar.CurrentRow;

            if (satir != null && satir.Cells["ID"].Value != null)
            {
                Kullanici guncel = new Kullanici
                {
                    ID = Convert.ToInt32(satir.Cells["ID"].Value),
                    AdSoyad = satir.Cells["AdSoyad"].Value?.ToString(),
                    Eposta = satir.Cells["Eposta"].Value?.ToString(),
                    Sifre = satir.Cells["Sifre"].Value?.ToString(),
                    Rol = satir.Cells["Rol"].Value?.ToString(),
                    ResimYol = satir.Cells["ResimYol"].Value?.ToString() ?? "resimikon"
                };

                if (adminCtrl.KullaniciGuncelle(guncel))
                {
                    KullanicilariYukle();
                }
            }
        }

        private void kullaniciSilButon_Click(object sender, EventArgs e)
        {
            var satir = dgvKullanicilar.CurrentRow;

            if (satir != null && satir.Cells["ID"].Value != null)
            {
                int id = Convert.ToInt32(satir.Cells["ID"].Value);

                DialogResult cevap = MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    if (adminCtrl.KullaniciSil(id))
                    {
                        KullanicilariYukle();
                    }
                }
            }
        }

        private void adminCıkısButon_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void aramatxt_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(aramatxt.Text))
            {
                KullanicilariYukle();
            }

            string aranan = aramatxt.Text.Trim();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                KullanicilariYukle();
                return;
            }

            var sonucListesi = adminCtrl.KullaniciAra(aranan);

            if (sonucListesi.Count > 0)
            {
                dgvKullanicilar.DataSource = new System.ComponentModel.BindingList<Kullanici>(sonucListesi);
            }
            else
            {
                MessageBox.Show("Aranan kriterlere uygun kullanıcı bulunamadı.");
                aramatxt.Clear();
                KullanicilariYukle();
            }
        }

        private void metinlerAramatxt_TextChanged(object sender, EventArgs e)
        {
            string aranan = metinlerAramatxt.Text;

            var filtrelenmisListe = new System.ComponentModel.BindingList<Metinler>(adminCtrl.MetinAra(aranan));

            dgvMetinler.DataSource = null;
            dgvMetinler.DataSource = filtrelenmisListe;
        }

        public void MetinleriYukle()
        {
            var veriListesi = new System.ComponentModel.BindingList<Metinler>(adminCtrl.TumMetinleriGetir());

            dgvMetinler.DataSource = null;
            dgvMetinler.DataSource = veriListesi;

            dgvMetinler.AllowUserToAddRows = true;
            dgvMetinler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMetinler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMetinler.RowTemplate.Height = 50;
        }

        private void metinSilButon_Click(object sender, EventArgs e)
        {
            var satir = dgvMetinler.CurrentRow;

            if (satir != null && satir.Cells["ID"].Value != null)
            {
                int id = Convert.ToInt32(satir.Cells["ID"].Value);

                DialogResult cevap = MessageBox.Show("Bu metni silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo);

                if (cevap == DialogResult.Yes)
                {
                    if (adminCtrl.MetinSil(id))
                    {
                        MetinleriYukle();
                    }
                }
            }
        }

        private void metinGuncelleButon_Click(object sender, EventArgs e)
        {
            var satir = dgvMetinler.CurrentRow;

            if (satir != null && satir.Cells["ID"].Value != null)
            {
                Metinler guncel = new Metinler
                {
                    ID = Convert.ToInt32(satir.Cells["ID"].Value),
                    Baslik = satir.Cells["Baslik"].Value?.ToString(),
                    ImlalıMetin = satir.Cells["ImlalıMetin"].Value?.ToString(),
                    ImlasizMetin = satir.Cells["ImlasizMetin"].Value?.ToString()
                };

                if (adminCtrl.MetinGuncelle(guncel))
                {
                    MessageBox.Show("Metin bilgileri güncellendi.");
                    MetinleriYukle();
                }
            }
        }

        private void metinEkleButon_Click(object sender, EventArgs e)
        {
            var satir = dgvMetinler.CurrentRow;

            if (satir == null || satir.Cells["Baslik"].Value == null)
            {
                MessageBox.Show("Lütfen boş satıra metin bilgilerini girin.");
                return;
            }

            Metinler yeni = new Metinler
            {
                Baslik = satir.Cells["Baslik"].Value?.ToString(),
                ImlalıMetin = satir.Cells["ImlalıMetin"].Value?.ToString(),
                ImlasizMetin = satir.Cells["ImlasizMetin"].Value?.ToString()
            };

            if (adminCtrl.MetinEkle(yeni))
            {
                MessageBox.Show("Metin başarıyla eklendi.");
                MetinleriYukle();
            }
        }

        private void dgvKullanicilar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvKullanicilar.Columns[e.ColumnIndex].Name == "ResimCol")
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Title = "Yeni Profil Resmi Seç";
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string hedefKlasor = Application.StartupPath;

                    string yeniDosyaAdi = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(ofd.FileName);
                    string hedefYol = System.IO.Path.Combine(hedefKlasor, yeniDosyaAdi);

                    System.IO.File.Copy(ofd.FileName, hedefYol, true);

                    dgvKullanicilar.Rows[e.RowIndex].Cells["ResimYol"].Value = yeniDosyaAdi;

                    dgvKullanicilar.InvalidateRow(e.RowIndex);

                    MessageBox.Show("Yeni resim tabloya eklendi!\nVeritabanına kalıcı olarak kaydetmek için satır seçiliyken 'Güncelle' butonuna basmayı unutmayın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}