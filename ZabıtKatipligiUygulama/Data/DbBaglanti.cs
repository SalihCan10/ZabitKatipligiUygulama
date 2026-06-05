using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZabıtKatipligiUygulama.Data
{
    internal class DbBaglanti
    {
        private string connectionString = "Server=localhost;Database=zabitkatip;Uid=root;Pwd=;";

        public MySqlConnection BaglantiAl()
        {
            return new MySqlConnection(connectionString);
        }

        public bool BaglantiTestEt()
        {
            using (MySqlConnection conn = BaglantiAl())
            {
                try
                {
                    conn.Open();

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı Bağlantı Hatası");

                    return false;
                }
            }
        }
    }
}
