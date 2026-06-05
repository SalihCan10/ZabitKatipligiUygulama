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
    public partial class KullaniciAnaSayfa : Form
    {
        AdminController adminCtrl = new AdminController();
        KullaniciController kullaniciCtrl = new KullaniciController();
        public int AktifKullaniciID { get; set; }

        public KullaniciAnaSayfa(int id)
        {
            InitializeComponent();
            AktifKullaniciID = id;
        }

        bool sinavBasladiMi = false;
        int kalanSaniye = 0;
        List<Metinler> tumMetinlerListesi;

        string secilenYeniResimYolu = "";
        string veritabanindakiEskiResimAdi = "";

        private void KullaniciAnaSayfa_Load(object sender, EventArgs e)
        {
            metinGormetxt.ReadOnly = true;
            metinGormetxt.Enabled = true;

            nupSure.Value = 3;
            imlasizRadio.Checked = true;
            metinGormetxt.ReadOnly = true;
            lblGeriSayim.Text = "03:00";

            tumMetinlerListesi = adminCtrl.TumMetinleriGetir();

            comboBasliklar.DataSource = tumMetinlerListesi;
            comboBasliklar.DisplayMember = "Baslik";
            comboBasliklar.ValueMember = "ID";
        }

        private void SeciliMetniGoster()
        {
            if (sinavBasladiMi) return;

            if (comboBasliklar.SelectedItem != null)
            {
                Metinler secilen = (Metinler)comboBasliklar.SelectedItem;

                if (imlaliRadio.Checked)
                {
                    metinGormetxt.Text = secilen.ImlalıMetin;
                }
                else if (imlasizRadio.Checked)
                {
                    metinGormetxt.Text = secilen.ImlasizMetin;
                }
            }
        }

        private void SinaviBitirVeKaydet()
        {
            string[] orijinalKelimeler = metinGormetxt.Text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            string[] yazilanKelimeler = metinYazmatxt.Text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int dogruSayisi = 0;
            int yanlisSayisi = 0;

            for (int i = 0; i < yazilanKelimeler.Length; i++)
            {
                if (i >= orijinalKelimeler.Length)
                {
                    yanlisSayisi++;
                    continue;
                }

                if (yazilanKelimeler[i].ToLower() == orijinalKelimeler[i].ToLower())
                {
                    dogruSayisi++;
                }
                else
                {
                    yanlisSayisi++;
                }
            }

            int kalanKelime = 0;
            if (orijinalKelimeler.Length > yazilanKelimeler.Length)
            {
                kalanKelime = orijinalKelimeler.Length - yazilanKelimeler.Length;
            }

            int toplamKelime = dogruSayisi + yanlisSayisi + kalanKelime;

            double oran = toplamKelime > 0 ? Math.Round((double)dogruSayisi / toplamKelime * 100, 2) : 0;

            Sonuclar yeniSonuc = new Sonuclar
            {
                KullaniciID = AktifKullaniciID,
                MetinID = Convert.ToInt32(comboBasliklar.SelectedValue),
                DogruKelimeSayisi = dogruSayisi,
                YanlisKelimeSayisi = yanlisSayisi,
                KalanKelimeSayisi = kalanKelime,
                ToplamKelimeSayisi = toplamKelime,
                DogrulukOrani = oran,
                MetinTuru = imlaliRadio.Checked ? "İmlalı" : "İmlasız",
                SinavSuresi = Convert.ToInt32(nupSure.Value) * 60,
                HataliTuslar = "",
                Tarih = DateTime.Now
            };

            if (kullaniciCtrl.SinavSonucunuKaydet(yeniSonuc))
            {
                MessageBox.Show($"Sınav Bitti!\n\n" +
                                $"Doğru Kelime: {dogruSayisi}\n" +
                                $"Yanlış Kelime: {yanlisSayisi}\n" +
                                $"Kalan Kelime: {kalanKelime}\n" +
                                $"Doğruluk Oranı: %{oran}",
                                "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void yenileBtn_Click(object sender, EventArgs e)
        {
            sinavBasladiMi = false;

            metinYazmatxt.Clear();
            metinYazmatxt.ReadOnly = false;

            comboBasliklar.Enabled = true;
            imlaliRadio.Enabled = true;
            imlasizRadio.Enabled = true;
            nupSure.Enabled = true;

            int secilenDk = Convert.ToInt32(nupSure.Value);
            lblGeriSayim.Text = string.Format("{0:D2}:00", secilenDk);

            metinYazmatxt.Focus();
        }

        private async void metinYazmatxt_TextChanged(object sender, EventArgs e)
        {
            if (!sinavBasladiMi && metinYazmatxt.Text.Trim().Length > 0)
            {
                sinavBasladiMi = true;

                kalanSaniye = Convert.ToInt32(nupSure.Value) * 60;

                comboBasliklar.Enabled = false;
                imlaliRadio.Enabled = false;
                imlasizRadio.Enabled = false;
                nupSure.Enabled = false;

                while (kalanSaniye > 0 && sinavBasladiMi)
                {
                    int dk = kalanSaniye / 60;
                    int sn = kalanSaniye % 60;

                    lblGeriSayim.Text = string.Format("{0:D2}:{1:D2}", dk, sn);

                    await Task.Delay(1000);

                    kalanSaniye--;
                }

                if (kalanSaniye <= 0 && sinavBasladiMi)
                {
                    lblGeriSayim.Text = "00:00";
                    metinYazmatxt.ReadOnly = true;
                    SinaviBitirVeKaydet();
                }
            }
        }

        private void nupSure_ValueChanged_1(object sender, EventArgs e)
        {
            if (!sinavBasladiMi)
            {
                int secilenDk = Convert.ToInt32(nupSure.Value);
                lblGeriSayim.Text = string.Format("{0:D2}:00", secilenDk);
            }
        }

        private void comboBasliklar_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            SeciliMetniGoster();
        }

        private void imlasizRadio_CheckedChanged_1(object sender, EventArgs e)
        {
            SeciliMetniGoster();
        }

        private void imlaliRadio_CheckedChanged_1(object sender, EventArgs e)
        {
            SeciliMetniGoster();
        }

        private void BilgileriEkranaBas()
        {
            Kullanici k = kullaniciCtrl.KullaniciBilgileriniGetir(AktifKullaniciID);

            if (k != null && !string.IsNullOrEmpty(k.AdSoyad))
            {
                adSoyadtxt.Text = k.AdSoyad;
                epostatxt.Text = k.Eposta;
                sifretxt.Text = k.Sifre;

                veritabanindakiEskiResimAdi = k.ResimYol;

                string tamResimYolu = "";
                if (!string.IsNullOrEmpty(k.ResimYol))
                {
                    tamResimYolu = System.IO.Path.Combine(Application.StartupPath, k.ResimYol);
                }

                if (!string.IsNullOrEmpty(tamResimYolu) && System.IO.File.Exists(tamResimYolu))
                {
                    profilpb.ImageLocation = tamResimYolu;
                    profilpb.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    profilpb.Image = null;
                    profilpb.ImageLocation = null;
                }
            }
        }

        private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
            {
                BilgileriEkranaBas();
            }
            else if (tabControl1.SelectedIndex == 2)
            {
                GecmisSonuclariYukle();
            }
        }

        private void bilgilerimKaydetbtn_Click(object sender, EventArgs e)
        {
            string kaydedilecekResimAdi = veritabanindakiEskiResimAdi;

            if (!string.IsNullOrEmpty(secilenYeniResimYolu))
            {
                string uzanti = System.IO.Path.GetExtension(secilenYeniResimYolu);
                kaydedilecekResimAdi = AktifKullaniciID.ToString() + "_" + DateTime.Now.Ticks.ToString() + uzanti;

                string hedefYol = System.IO.Path.Combine(Application.StartupPath, kaydedilecekResimAdi);
                System.IO.File.Copy(secilenYeniResimYolu, hedefYol, true);
            }

            Kullanici k = new Kullanici
            {
                ID = AktifKullaniciID,
                AdSoyad = adSoyadtxt.Text,
                Eposta = epostatxt.Text,
                Sifre = sifretxt.Text,
                ResimYol = kaydedilecekResimAdi
            };

            if (kullaniciCtrl.KullaniciBilgileriniGuncelle(k))
            {
                MessageBox.Show("Bilgileriniz başarıyla güncellendi!");
                secilenYeniResimYolu = "";
                veritabanindakiEskiResimAdi = kaydedilecekResimAdi;
            }
        }

        private void profilpb_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                profilpb.ImageLocation = ofd.FileName;
                profilpb.SizeMode = PictureBoxSizeMode.Zoom;
                secilenYeniResimYolu = ofd.FileName;
            }
        }

        private void GecmisSonuclariYukle()
        {
            System.Data.DataTable sonuclarDt = kullaniciCtrl.KullaniciSonuclariniGetir(AktifKullaniciID);

            dgwSonuclartablo.DataSource = sonuclarDt;

            if (dgwSonuclartablo.Columns.Count > 0)
            {
                dgwSonuclartablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgwSonuclartablo.ReadOnly = true;
                dgwSonuclartablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }

            chartHaftalik.Series.Clear();

            System.Windows.Forms.DataVisualization.Charting.Series dogruSeri = new System.Windows.Forms.DataVisualization.Charting.Series("Doğru");
            dogruSeri.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            dogruSeri.Color = Color.SeaGreen;

            System.Windows.Forms.DataVisualization.Charting.Series yanlisSeri = new System.Windows.Forms.DataVisualization.Charting.Series("Yanlış");
            yanlisSeri.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            yanlisSeri.Color = Color.Crimson;

            System.Windows.Forms.DataVisualization.Charting.Series kalanSeri = new System.Windows.Forms.DataVisualization.Charting.Series("Kalan");
            kalanSeri.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            kalanSeri.Color = Color.DarkOrange;

            foreach (System.Data.DataRow row in sonuclarDt.Rows)
            {
                DateTime tarih = Convert.ToDateTime(row["Tarih"]);

                string xEkseni = tarih.ToString("dddd HH:mm");

                dogruSeri.Points.AddXY(xEkseni, Convert.ToInt32(row["Doğru"]));
                yanlisSeri.Points.AddXY(xEkseni, Convert.ToInt32(row["Yanlış"]));
                kalanSeri.Points.AddXY(xEkseni, Convert.ToInt32(row["Kalan"]));
            }

            chartHaftalik.Series.Add(dogruSeri);
            chartHaftalik.Series.Add(yanlisSeri);
            chartHaftalik.Series.Add(kalanSeri);
        }
    }
}