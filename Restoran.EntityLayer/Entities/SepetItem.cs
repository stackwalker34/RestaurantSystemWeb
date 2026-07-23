using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.EntityLayer.Entities
{
    public class SepetItem
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public string UrunResim { get; set; }
        public decimal Fiyat { get; set; }
        public int Adet { get; set; }

        public decimal Toplam => Fiyat * Adet;
    }
}
