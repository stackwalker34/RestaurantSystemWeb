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

    public class OnlineSiparisManager : IOnlineSiparisService
    {
        private readonly IGenericDal<OnlineSiparis> _siparisDal;

        public OnlineSiparisManager(IGenericDal<OnlineSiparis> siparisDal)
        {
            _siparisDal = siparisDal;
        }

        public void SiparisEkle(OnlineSiparis siparis) => _siparisDal.Ekle(siparis);
        public void SiparisSil(OnlineSiparis siparis) => _siparisDal.Sil(siparis);
        public void SiparisGuncelle(OnlineSiparis siparis) => _siparisDal.Guncelle(siparis);
        public OnlineSiparis GetSiparisById(int id) => _siparisDal.GetById(id);
        public List<OnlineSiparis> GetAllSiparisler() => _siparisDal.GetAll();

        public List<OnlineSiparis> GetSiparisByDurum(string durum)
            => _siparisDal.GetAll(x => x.Durum == durum);
    }
}
