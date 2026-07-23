using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface IIletisimService
    {
        void IletisimEkle(Iletisim iletisim);
        void IletisimSil(Iletisim iletisim);
        void IletisimGuncelle(Iletisim iletisim);
        Iletisim GetIletisimById(int id);
        List<Iletisim> GetAllIletisimler();
        List<Iletisim> GetOkunmamisMesajlar();
    }
}
