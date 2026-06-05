using MySql.Data.MySqlClient;
using System;
using System.Data;
using ZabıtKatipligiUygulama.Data;
using ZabıtKatipligiUygulama.Models;

namespace ZabıtKatipligiUygulama.Controllers
{
    public class KullaniciController
    {
        DbBaglanti db = new DbBaglanti();

        public bool SinavSonucunuKaydet(Sonuclar s)
        {
            try
            {
                using (MySql.Data.MySqlClient.MySqlConnection conn = db.BaglantiAl())
                {
                    string query = @"INSERT INTO sonuclar 
                        (kullanici_id, metin_id, dogru_kelime_sayisi, yanlis_kelime_sayisi, kalan_kelime_sayisi, toplam_kelime_sayisi, dogruluk_orani, tarih, metin_turu, sinav_suresi, hatali_tuslar) 
                        VALUES (@kId, @mId, @dogru, @yanlis, @kalan, @toplam, @oran, @tarih, @tur, @sure, @hatali)";

                    MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@kId", s.KullaniciID);
                    cmd.Parameters.AddWithValue("@mId", s.MetinID);
                    cmd.Parameters.AddWithValue("@dogru", s.DogruKelimeSayisi);
                    cmd.Parameters.AddWithValue("@yanlis", s.YanlisKelimeSayisi);
                    cmd.Parameters.AddWithValue("@kalan", s.KalanKelimeSayisi);
                    cmd.Parameters.AddWithValue("@toplam", s.ToplamKelimeSayisi);
                    cmd.Parameters.AddWithValue("@oran", s.DogrulukOrani);
                    cmd.Parameters.AddWithValue("@tarih", s.Tarih);
                    cmd.Parameters.AddWithValue("@tur", s.MetinTuru);
                    cmd.Parameters.AddWithValue("@sure", s.SinavSuresi);
                    cmd.Parameters.AddWithValue("@hatali", s.HataliTuslar ?? "");

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Sınav sonucu kaydedilirken hata oluştu: " + ex.Message);
                return false;
            }
        }

        public Kullanici KullaniciBilgileriniGetir(int id)
        {
            Kullanici k = new Kullanici();
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "SELECT * FROM kullanicilar WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            k.ID = Convert.ToInt32(dr["id"]);
                            k.AdSoyad = dr["ad_soyad"].ToString();
                            k.Eposta = dr["eposta"].ToString();
                            k.Sifre = dr["sifre"].ToString();
                            k.ResimYol = dr["resim_yolu"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
            return k;
        }

        public bool KullaniciBilgileriniGuncelle(Kullanici k)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "UPDATE kullanicilar SET ad_soyad=@ad, eposta=@eposta, sifre=@sifre, resim_yolu=@resim WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@ad", k.AdSoyad);
                    cmd.Parameters.AddWithValue("@eposta", k.Eposta);
                    cmd.Parameters.AddWithValue("@sifre", k.Sifre);
                    cmd.Parameters.AddWithValue("@resim", k.ResimYol ?? "");
                    cmd.Parameters.AddWithValue("@id", k.ID);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return false;
            }
        }

        public System.Data.DataTable KullaniciSonuclariniGetir(int kullaniciId)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            try
            {
                using (MySql.Data.MySqlClient.MySqlConnection conn = db.BaglantiAl())
                {
                    string query = @"SELECT 
                                m.baslik AS 'Metin Başlığı',
                                s.dogru_kelime_sayisi AS 'Doğru',
                                s.yanlis_kelime_sayisi AS 'Yanlış',
                                s.kalan_kelime_sayisi AS 'Kalan',
                                s.toplam_kelime_sayisi AS 'Toplam',
                                s.dogruluk_orani AS 'Oran (%)',
                                s.sinav_suresi AS 'Süre (sn)',
                                s.metin_turu AS 'Tür',
                                s.tarih AS 'Tarih'
                             FROM sonuclar s
                             LEFT JOIN metinler m ON s.metin_id = m.id
                             WHERE s.kullanici_id = @kId 
                             AND s.tarih >= DATE_SUB(NOW(), INTERVAL 7 DAY)
                             ORDER BY s.tarih ASC";

                    MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@kId", kullaniciId);

                    conn.Open();
                    MySql.Data.MySqlClient.MySqlDataAdapter da = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Hata: " + ex.Message);
            }
            return dt;
        }
    }
}