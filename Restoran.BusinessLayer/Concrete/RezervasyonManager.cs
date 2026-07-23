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
    public class RezervasyonManager : IRezervasyonService
    {
        private readonly IGenericDal<Rezervasyon> _rezervasyonDal;

        public RezervasyonManager(IGenericDal<Rezervasyon> rezervasyonDal)
        {
            _rezervasyonDal = rezervasyonDal;
        }

        public void RezervasyonEkle(Rezervasyon rezervasyon) => _rezervasyonDal.Ekle(rezervasyon);
        public void RezervasyonSil(Rezervasyon rezervasyon) => _rezervasyonDal.Sil(rezervasyon);
        public void RezervasyonGuncelle(Rezervasyon rezervasyon) => _rezervasyonDal.Guncelle(rezervasyon);
        public Rezervasyon GetRezervasyonById(int id) => _rezervasyonDal.GetById(id);
        public List<Rezervasyon> GetAllRezervasyonlar() => _rezervasyonDal.GetAll();

        public List<Rezervasyon> GetOnaylanmamisRezervasyonlar()
            => _rezervasyonDal.GetAll(x => x.Onaylandi == false);
    }
}
