using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface ISosyalService
    {
        void SosyalEkle(Sosyal sosyal);
        void SosyalSil(Sosyal sosyal);
        void SosyalGuncelle(Sosyal sosyal);
        Sosyal GetSosyalById(int id);
        List<Sosyal> GetAllSosyaller();
    }
}
