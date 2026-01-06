using System;

namespace BMKOtel.Entities
{
    public class DailyReport
    {
        public DateTime Tarih { get; set; }      
        public string MusteriAdi { get; set; }
        public string OdaNo { get; set; }
        public string OdaTipi { get; set; }
        public decimal Fiyat { get; set; }
        public string OdaDurumu { get; set; }

        public DateTime GirisTarihi { get; set; }
        public DateTime CikisTarihi { get; set; }
    }
}