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
    public class GirisController
    {
        DbBaglanti db = new DbBaglanti();

        public Kullanici GirisYap(string eposta, string sifre)
        {
            try
            {
                using (MySqlConnection conn = db.BaglantiAl())
                {
                    string query = "SELECT * FROM kullanicilar WHERE eposta = @mail AND sifre = @sifre";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mail", eposta);
                    cmd.Parameters.AddWithValue("@sifre", sifre);

                    conn.Open();

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Kullanici()
                            {
                                ID = Convert.ToInt32(reader["id"]),
                                AdSoyad = reader["ad_soyad"].ToString(),
                                Eposta = reader["eposta"].ToString(),
                                Rol = reader["rol"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu");
            }

            return null; 
        }
    }
}
