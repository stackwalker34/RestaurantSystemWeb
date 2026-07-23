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
    public class SosyalManager : ISosyalService
    {
        private readonly IGenericDal<Sosyal> _sosyalDal;

        public SosyalManager(IGenericDal<Sosyal> sosyalDal)
        {
            _sosyalDal = sosyalDal;
        }

        public void SosyalEkle(Sosyal sosyal) => _sosyalDal.Ekle(sosyal);
        public void SosyalSil(Sosyal sosyal) => _sosyalDal.Sil(sosyal);
        public void SosyalGuncelle(Sosyal sosyal) => _sosyalDal.Guncelle(sosyal);
        public Sosyal GetSosyalById(int id) => _sosyalDal.GetById(id);
        public List<Sosyal> GetAllSosyaller() => _sosyalDal.GetAll();
    }
}
