using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface IHakkimizdaService
    {
        void HakkimizdaEkle(Hakkimizda hakkimizda);
        void HakkimizdaSil(Hakkimizda hakkimizda);
        void HakkimizdaGuncelle(Hakkimizda hakkimizda);
        Hakkimizda GetHakkimizdaById(int id);
        List<Hakkimizda> GetAllHakkimizda();
    }
}
