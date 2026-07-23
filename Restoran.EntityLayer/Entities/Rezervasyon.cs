using Restoran.EntityLayer.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.EntityLayer.Entities
{
    public class Rezervasyon : BaseEntity
    {
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public int KisiSayisi { get; set; }
        public DateTime RezervasyonTarihi { get; set; }
        public string Mesaj { get; set; }
        public bool Onaylandi { get; set; }
    }
}
