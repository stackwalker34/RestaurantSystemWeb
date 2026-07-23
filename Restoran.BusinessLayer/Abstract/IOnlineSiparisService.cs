using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.BusinessLayer.Abstract
{
    public interface IOnlineSiparisService
    {
        void SiparisEkle(OnlineSiparis siparis);
        void SiparisSil(OnlineSiparis siparis);
        void SiparisGuncelle(OnlineSiparis siparis);
        OnlineSiparis GetSiparisById(int id);
        List<OnlineSiparis> GetAllSiparisler();
        List<OnlineSiparis> GetSiparisByDurum(string durum);
    }

}
