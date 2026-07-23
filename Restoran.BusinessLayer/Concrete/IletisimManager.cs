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
    public class IletisimManager : IIletisimService
    {
        private readonly IGenericDal<Iletisim> _iletisimDal;

        public IletisimManager(IGenericDal<Iletisim> iletisimDal)
        {
            _iletisimDal = iletisimDal;
        }

        public void IletisimEkle(Iletisim iletisim) => _iletisimDal.Ekle(iletisim);
        public void IletisimSil(Iletisim iletisim) => _iletisimDal.Sil(iletisim);
        public void IletisimGuncelle(Iletisim iletisim) => _iletisimDal.Guncelle(iletisim);
        public Iletisim GetIletisimById(int id) => _iletisimDal.GetById(id);
        public List<Iletisim> GetAllIletisimler() => _iletisimDal.GetAll();

        public List<Iletisim> GetOkunmamisMesajlar()
            => _iletisimDal.GetAll(x => x.Okundu == false);
    }
}
