using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface IKategoriService
    {
        void KategoriEkle(Kategori kategori);
        void KategoriSil(Kategori kategori);
        void KategoriGuncelle(Kategori kategori);
        Kategori GetKategoriById(int id);
        List<Kategori> GetAllKategoriler();
    }
}
