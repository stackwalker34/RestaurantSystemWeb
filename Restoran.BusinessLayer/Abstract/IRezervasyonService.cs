using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface IRezervasyonService
    {
        void RezervasyonEkle(Rezervasyon rezervasyon);
        void RezervasyonSil(Rezervasyon rezervasyon);
        void RezervasyonGuncelle(Rezervasyon rezervasyon);
        Rezervasyon GetRezervasyonById(int id);
        List<Rezervasyon> GetAllRezervasyonlar();
        List<Rezervasyon> GetOnaylanmamisRezervasyonlar();
    }
}
