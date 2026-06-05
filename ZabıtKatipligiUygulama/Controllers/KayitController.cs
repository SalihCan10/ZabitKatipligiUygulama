using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZabıtKatipligiUygulama.Data;
using ZabıtKatipligiUygulama.Models;

namespace ZabıtKatipligiUygulama.Controllers
{
    public class KayitController
    {
        DbBaglanti db = new DbBaglanti();

        public bool KullaniciKaydet(Kullanici yeniKullanici)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "INSERT INTO kullanicilar (ad_soyad, eposta, sifre, rekor, rol, resim_yolu) VALUES (@adsoyad, @mail, @sifre, @rekor, @rol, @resim)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@adsoyad", yeniKullanici.AdSoyad);
                    cmd.Parameters.AddWithValue("@mail", yeniKullanici.Eposta);
                    cmd.Parameters.AddWithValue("@sifre", yeniKullanici.Sifre);
                    cmd.Parameters.AddWithValue("@rekor", yeniKullanici.Rekor);
                    cmd.Parameters.AddWithValue("@rol", yeniKullanici.Rol);
                    cmd.Parameters.AddWithValue("@resim", yeniKullanici.ResimYol);

                    conn.Open();
                    int etkilenenSatir = cmd.ExecuteNonQuery();

                    return etkilenenSatir > 0;
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    MessageBox.Show("Bu e-posta zaten kayıtlı!");
                else
                    MessageBox.Show("Veritabanı Hatası!");

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu!");
                return false;
            }
        }
    }
}
