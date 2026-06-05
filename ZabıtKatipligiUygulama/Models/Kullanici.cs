using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZabıtKatipligiUygulama.Models
{
    public class Kullanici
    {
        public int ID { get; set; }
        public string AdSoyad { get; set; }
        public string Sifre { get; set; }
        public string Eposta { get; set; }
        public string Rol { get; set; }
        public int Rekor { get; set; }

        public Kullanici()
        {
            Rol = "Kullanıcı";
        }

        public string ResimYol { get; set; }
    }
}
