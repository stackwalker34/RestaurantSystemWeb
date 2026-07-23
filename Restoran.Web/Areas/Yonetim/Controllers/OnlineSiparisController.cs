using Restoran.BusinessLayer.Concrete;
using Restoran.DataAccessLayer.Concrete;
using Restoran.DataAccessLayer.Context;
using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restoran.Web.Areas.Yonetim.Controllers
{
    public class OnlineSiparisController : Controller
    {
        private readonly OnlineSiparisManager _siparisManager;

        public OnlineSiparisController()
        {
            var context = new AppDbContext();
            _siparisManager = new OnlineSiparisManager(
                new GenericRepository<OnlineSiparis>(context));
        }

        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Sipariş Yönetimi";
            var siparisler = _siparisManager.GetAllSiparisler();
            return View(siparisler);
        }

        public ActionResult Detay(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Sipariş Detayı";
            var siparis = _siparisManager.GetSiparisById(id);
            return View(siparis);
        }

        public ActionResult DurumGuncelle(int id, string durum)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var siparis = _siparisManager.GetSiparisById(id);
            siparis.Durum = durum;
            _siparisManager.SiparisGuncelle(siparis);
            return RedirectToAction("Index", "OnlineSiparis", new { area = "Yonetim" });
        }

        public ActionResult Sil(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var siparis = _siparisManager.GetSiparisById(id);
            _siparisManager.SiparisSil(siparis);
            return RedirectToAction("Index", "OnlineSiparis", new { area = "Yonetim" });
        }
    }
}