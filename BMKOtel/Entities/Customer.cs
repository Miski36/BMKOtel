using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMKOtel.Entities
{
    public class Customer
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TC { get; set; }
        public string OdaNo { get; set; }
        public string OdaTipi { get; set; }
        public decimal Fiyat { get; set; }
        public DateTime GirisTarihi { get; set; }
        public DateTime CikisTarihi { get; set; }
        //public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
    

