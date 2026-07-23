using Restoran.BusinessLayer.Abstract;
using Restoran.DataAccessLayer.Abstract;
using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Concrete
{
    public class KategoriManager : IKategoriService
    {
        private readonly IGenericDal<Kategori> _kategoriDal;

        public KategoriManager(IGenericDal<Kategori> kategoriDal)
        {
            _kategoriDal = kategoriDal;
        }

        public void KategoriEkle(Kategori kategori) => _kategoriDal.Ekle(kategori);
        public void KategoriSil(Kategori kategori) => _kategoriDal.Sil(kategori);
        public void KategoriGuncelle(Kategori kategori) => _kategoriDal.Guncelle(kategori);
        public Kategori GetKategoriById(int id) => _kategoriDal.GetById(id);
        public List<Kategori> GetAllKategoriler() => _kategoriDal.GetAll();
    }
}
