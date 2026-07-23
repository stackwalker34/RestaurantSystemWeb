using Restoran.EntityLayer.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.EntityLayer.Entities
{
    public class OnlineSiparisDetay : BaseEntity
    {
        public int OnlineSiparisId { get; set; }
        public int UrunId { get; set; }
        public int Adet { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        [NotMapped]
        public decimal Toplam => Adet * BirimFiyat;

        [ForeignKey("OnlineSiparisId")]
        public virtual OnlineSiparis OnlineSiparis { get; set; }

        [ForeignKey("UrunId")]
        public virtual Urun Urun { get; set; }
    }
}
