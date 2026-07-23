using Restoran.EntityLayer.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.EntityLayer.Entities
{
    public class OnlineSiparis : BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public DateTime SiparisTarihi { get; set; }
        public string Durum { get; set; }
        // "Bekliyor", "Hazirlaniyor", "Yolda", "Teslim Edildi"

        public decimal ToplamTutar { get; set; }
        public string Not { get; set; }

        public virtual ICollection<OnlineSiparisDetay> SiparisDetaylari { get; set; }
    }
}
