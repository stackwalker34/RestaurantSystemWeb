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
    public class SosyalController : Controller
    {
        private readonly SosyalManager _sosyalManager;

        public SosyalController()
        {
            var context = new AppDbContext();
            _sosyalManager = new SosyalManager(
                new GenericRepository<Sosyal>(context));
        }

        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Sosyal Medya Yönetimi";
            var sosyaller = _sosyalManager.GetAllSosyaller();
            return View(sosyaller);
        }

        [HttpGet]
        public ActionResult Ekle()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Yeni Sosyal Medya Ekle";
            return View();
        }

        [HttpPost]
        public ActionResult Ekle(Sosyal sosyal)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _sosyalManager.SosyalEkle(sosyal);
            return RedirectToAction("Index", "Sosyal", new { area = "Yonetim" });
        }

        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Sosyal Medya Düzenle";
            var sosyal = _sosyalManager.GetSosyalById(id);
            return View(sosyal);
        }

        [HttpPost]
        public ActionResult Duzenle(Sosyal sosyal)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _sosyalManager.SosyalGuncelle(sosyal);
            return RedirectToAction("Index", "Sosyal", new { area = "Yonetim" });
        }

        public ActionResult Sil(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var sosyal = _sosyalManager.GetSosyalById(id);
            _sosyalManager.SosyalSil(sosyal);
            return RedirectToAction("Index", "Sosyal", new { area = "Yonetim" });
        }
    }
}