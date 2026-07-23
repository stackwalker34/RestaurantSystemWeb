using Restoran.EntityLayer.Entities.Base;
using System.Collections.Generic;

namespace Restoran.EntityLayer.Entities
{
    public class Kategori : BaseEntity
    {
        public string KategoriAdi { get; set; }
        public string KategoriResim { get; set; }
        public bool AktifMi { get; set; }

        public virtual ICollection<Urun> Urunler { get; set; }
    }
}
