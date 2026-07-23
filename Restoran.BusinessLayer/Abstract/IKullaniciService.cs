using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface IKullaniciService
    {
        void KullaniciEkle(Kullanici kullanici);
        void KullaniciSil(Kullanici kullanici);
        void KullaniciGuncelle(Kullanici kullanici);
        Kullanici GetKullaniciById(int id);
        List<Kullanici> GetAllKullanicilar();
        Kullanici GirisYap(string kullaniciAdi, string sifre);
    }
}
