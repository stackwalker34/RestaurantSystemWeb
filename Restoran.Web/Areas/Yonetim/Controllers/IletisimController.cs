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
    public class IletisimController : Controller
    {
        private readonly IletisimManager _iletisimManager;

        public IletisimController()
        {
            var context = new AppDbContext();
            _iletisimManager = new IletisimManager(
                new GenericRepository<Iletisim>(context));
        }

        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Mesaj Yönetimi";
            var mesajlar = _iletisimManager.GetAllIletisimler();
            return View(mesajlar);
        }

        public ActionResult Detay(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Mesaj Detayı";
            var mesaj = _iletisimManager.GetIletisimById(id);

            if (!mesaj.Okundu)
            {
                mesaj.Okundu = true;
                _iletisimManager.IletisimGuncelle(mesaj);
            }

            return View(mesaj);
        }

        public ActionResult Sil(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var mesaj = _iletisimManager.GetIletisimById(id);
            _iletisimManager.IletisimSil(mesaj);
            return RedirectToAction("Index", "Iletisim", new { area = "Yonetim" });
        }
    }
}