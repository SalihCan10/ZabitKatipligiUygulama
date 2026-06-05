using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZabıtKatipligiUygulama.Models
{
    public class Sonuclar
    {
        public int ID { get; set; }
        public int KullaniciID { get; set; }
        public int MetinID { get; set; }
        public int DogruKelimeSayisi { get; set; }
        public int YanlisKelimeSayisi { get; set; }
        public int KalanKelimeSayisi { get; set; }
        public int ToplamKelimeSayisi { get; set; }
        public double DogrulukOrani { get; set; }
        public DateTime Tarih { get; set; }
        public string MetinTuru { get; set; }
        public int SinavSuresi { get; set; }
        public string HataliTuslar { get; set; }

        public Sonuclar()
        {
            Tarih = DateTime.Now;
        }
    }
}
