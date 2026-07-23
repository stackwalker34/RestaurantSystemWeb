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
    public class KullaniciManager : IKullaniciService
    {
        private readonly IGenericDal<Kullanici> _kullaniciDal;

        public KullaniciManager(IGenericDal<Kullanici> kullaniciDal)
        {
            _kullaniciDal = kullaniciDal;
        }

        public void KullaniciEkle(Kullanici kullanici) => _kullaniciDal.Ekle(kullanici);
        public void KullaniciSil(Kullanici kullanici) => _kullaniciDal.Sil(kullanici);
        public void KullaniciGuncelle(Kullanici kullanici) => _kullaniciDal.Guncelle(kullanici);
        public Kullanici GetKullaniciById(int id) => _kullaniciDal.GetById(id);
        public List<Kullanici> GetAllKullanicilar() => _kullaniciDal.GetAll();

        public Kullanici GirisYap(string kullaniciAdi, string sifre)
            => _kullaniciDal.GetAll(x =>
                x.KullaniciAdi == kullaniciAdi &&
                x.Sifre == sifre &&
                x.AktifMi == true)
               .FirstOrDefault();
    }
}
