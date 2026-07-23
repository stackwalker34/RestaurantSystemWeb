using Restoran.EntityLayer.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.EntityLayer.Entities
{
    public class Sosyal : BaseEntity
    {
        public string Platform { get; set; }  // Instagram, Facebook vb.
        public string Url { get; set; }
        public string Ikon { get; set; }      // FontAwesome class
    }
}
