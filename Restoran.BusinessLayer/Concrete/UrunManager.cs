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
    public class UrunManager : IUrunService
    {
        private readonly IGenericDal<Urun> _urunDal;

        public UrunManager(IGenericDal<Urun> urunDal)
        {
            _urunDal = urunDal;
        }

        public void UrunEkle(Urun urun) => _urunDal.Ekle(urun);
        public void UrunSil(Urun urun) => _urunDal.Sil(urun);
        public void UrunGuncelle(Urun urun) => _urunDal.Guncelle(urun);
        public Urun GetUrunById(int id) => _urunDal.GetById(id);
        public List<Urun> GetAllUrunler() => _urunDal.GetAll();

        public List<Urun> GetUrunlerByKategori(int kategoriId)
            => _urunDal.GetAll(x => x.KategoriId == kategoriId);
    }
}
