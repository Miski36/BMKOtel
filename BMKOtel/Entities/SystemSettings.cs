using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMKOtel.Entities
{
    public class SystemSettings
    {
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
        public string Email { get; set; }

        public string OtelAdi { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }

        public string Dil { get; set; }

        public bool OtomatikYedekleme { get; set; }
        public bool SmsBildirimleri { get; set; }
    }
}