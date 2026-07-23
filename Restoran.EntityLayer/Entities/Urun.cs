using Restoran.EntityLayer.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restoran.EntityLayer.Entities
{
    public class Urun : BaseEntity
    {
        public string UrunAdi { get; set; }
        public string UrunAciklama { get; set; }
        public string UrunHikayesi { get; set; }

        [Column(TypeName = "money")]
        public decimal Fiyat { get; set; }

        public string UrunResim { get; set; }
        public bool AktifMi { get; set; }

        public int KategoriId { get; set; }
        [ForeignKey("KategoriId")]
        public virtual Kategori Kategori { get; set; }
    }
}
