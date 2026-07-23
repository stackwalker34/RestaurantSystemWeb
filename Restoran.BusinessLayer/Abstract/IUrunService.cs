using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface IUrunService
    {
        void UrunEkle(Urun urun);
        void UrunSil(Urun urun);
        void UrunGuncelle(Urun urun);
        Urun GetUrunById(int id);
        List<Urun> GetAllUrunler();
        List<Urun> GetUrunlerByKategori(int kategoriId);
    }
}
