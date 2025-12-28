using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMKOtel.Entities
{
    public class Room
    {
        public string OdaNo { get; set; }
        public string OdaTipi { get; set; }
        public decimal Fiyat { get; set; }
        public bool OdaDurumu { get; set; } // true = dolu, false = boş

      //  public static implicit operator Room(Room v)
       // {
         //   throw new NotImplementedException();
      //  }
    }
}
