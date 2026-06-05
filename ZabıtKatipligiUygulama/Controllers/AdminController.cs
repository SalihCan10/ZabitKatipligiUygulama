using Google.Protobuf.WellKnownTypes;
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
    public class AdminController
    {
        DbBaglanti db = new DbBaglanti();

        // Kullanıcılar

        public List<Kullanici> TumKullanicilariGetir()
        {
            List<Kullanici> liste = new List<Kullanici>();
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "SELECT * FROM kullanicilar";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Kullanici()
                            {
                                ID = Convert.ToInt32(reader["id"]),
                                AdSoyad = reader["ad_soyad"].ToString(),
                                Eposta = reader["eposta"].ToString(),
                                Sifre = reader["sifre"].ToString(),
                                Rol = reader["rol"].ToString(),
                                Rekor = Convert.ToInt32(reader["rekor"]),
                                ResimYol = reader["resim_yolu"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            return liste;
        }

        public bool KullaniciEkle(Kullanici k)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "INSERT INTO kullanicilar (ad_soyad, eposta, sifre, rol, rekor, resim_yolu) VALUES (@ad, @mail, @sifre, @rol, @rekor, @resim)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ad", k.AdSoyad);
                    cmd.Parameters.AddWithValue("@mail", k.Eposta);
                    cmd.Parameters.AddWithValue("@sifre", k.Sifre);
                    cmd.Parameters.AddWithValue("@rol", k.Rol);
                    cmd.Parameters.AddWithValue("@rekor", k.Rekor);
                    cmd.Parameters.AddWithValue("@resim", k.ResimYol);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); return false; }
        }

        public bool KullaniciGuncelle(Kullanici k)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "UPDATE kullanicilar SET ad_soyad=@ad, eposta=@mail, sifre=@sifre, rol=@rol, resim_yolu=@resim WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ad", k.AdSoyad);
                    cmd.Parameters.AddWithValue("@mail", k.Eposta);
                    cmd.Parameters.AddWithValue("@sifre", k.Sifre);
                    cmd.Parameters.AddWithValue("@rol", k.Rol);
                    cmd.Parameters.AddWithValue("@resim", k.ResimYol);
                    cmd.Parameters.AddWithValue("@id", k.ID);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); return false; }
        }

        public bool KullaniciSil(int id)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "DELETE FROM kullanicilar WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); return false; }
        }

        // Arama

        public List<Kullanici> KullaniciAra(string arananIsim)
        {
            List<Kullanici> liste = new List<Kullanici>();
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "SELECT * FROM kullanicilar WHERE ad_soyad LIKE @isim";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@isim", "%" + arananIsim + "%");

                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Kullanici()
                            {
                                ID = Convert.ToInt32(reader["id"]),
                                AdSoyad = reader["ad_soyad"].ToString(),
                                Eposta = reader["eposta"].ToString(),
                                Sifre = reader["sifre"].ToString(),
                                Rol = reader["rol"].ToString(),
                                Rekor = Convert.ToInt32(reader["rekor"]),
                                ResimYol = reader["resim_yolu"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama işlemi sırasında bir hata oluştu!");
            }
            return liste;
        }

        public List<Metinler> MetinAra(string arananBaslik)
        {
            List<Metinler> liste = new List<Metinler>();
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "SELECT * FROM metinler WHERE baslik LIKE @baslik";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@baslik", "%" + arananBaslik + "%");

                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Metinler()
                            {
                                ID = Convert.ToInt32(reader["id"]),
                                Baslik = reader["baslik"].ToString(),
                                ImlasizMetin = reader["imlasiz_metin"].ToString(),
                                ImlalıMetin = reader["imlali_metin"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Metin arama işlemi sırasında bir hata oluştu!");
            }
            return liste;
        }

        // Metinler

        public List<Metinler> TumMetinleriGetir()
        {
            List<Metinler> liste = new List<Metinler>();
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "SELECT * FROM metinler";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Metinler()
                            {
                                ID = Convert.ToInt32(reader["id"]),
                                Baslik = reader["baslik"].ToString(),
                                ImlasizMetin = reader["imlasiz_metin"].ToString(),
                                ImlalıMetin = reader["imlali_metin"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            return liste;
        }

        public bool MetinEkle(Metinler m)
        {
            using (MySqlConnection conn = db.BaglantiAl())
            {
                string query = "INSERT INTO metinler (baslik, imlasiz_metin, imlali_metin) VALUES (@b, @is, @il)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@b", m.Baslik);
                cmd.Parameters.AddWithValue("@is", m.ImlasizMetin);
                cmd.Parameters.AddWithValue("@il", m.ImlalıMetin);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool MetinGuncelle(Metinler m)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "UPDATE metinler SET baslik=@baslik, imlasiz_metin=@imlasiz, imlali_metin=@imlali WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@baslik", m.Baslik);
                    cmd.Parameters.AddWithValue("@imlasiz", m.ImlasizMetin);
                    cmd.Parameters.AddWithValue("@imlali", m.ImlalıMetin);
                    cmd.Parameters.AddWithValue("@id", m.ID);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex) { 
                MessageBox.Show("Güncelleme Hatası!"); 
                return false; 
            }
        }

        public bool MetinSil(int id)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "DELETE FROM metinler WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Metin silme hatası!");
                return false;
            }
        }
    }
}
