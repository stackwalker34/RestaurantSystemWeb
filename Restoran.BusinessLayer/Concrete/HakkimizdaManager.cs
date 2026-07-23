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
    public class HakkimizdaManager : IHakkimizdaService
    {
        private readonly IGenericDal<Hakkimizda> _hakkimizdaDal;

        public HakkimizdaManager(IGenericDal<Hakkimizda> hakkimizdaDal)
        {
            _hakkimizdaDal = hakkimizdaDal;
        }

        public void HakkimizdaEkle(Hakkimizda hakkimizda) => _hakkimizdaDal.Ekle(hakkimizda);
        public void HakkimizdaSil(Hakkimizda hakkimizda) => _hakkimizdaDal.Sil(hakkimizda);
        public void HakkimizdaGuncelle(Hakkimizda hakkimizda) => _hakkimizdaDal.Guncelle(hakkimizda);
        public Hakkimizda GetHakkimizdaById(int id) => _hakkimizdaDal.GetById(id);
        public List<Hakkimizda> GetAllHakkimizda() => _hakkimizdaDal.GetAll();
    }
}
