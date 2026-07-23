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
    public class RezervasyonController : Controller
    {
        private readonly RezervasyonManager _rezervasyonManager;

        public RezervasyonController()
        {
            var context = new AppDbContext();
            _rezervasyonManager = new RezervasyonManager(
                new GenericRepository<Rezervasyon>(context));
        }

        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Rezervasyon Yönetimi";
            var rezervasyonlar = _rezervasyonManager.GetAllRezervasyonlar();
            return View(rezervasyonlar);
        }

        public ActionResult Onayla(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var rezervasyon = _rezervasyonManager.GetRezervasyonById(id);
            rezervasyon.Onaylandi = true;
            _rezervasyonManager.RezervasyonGuncelle(rezervasyon);
            return RedirectToAction("Index", "Rezervasyon", new { area = "Yonetim" });
        }

        public ActionResult Reddet(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var rezervasyon = _rezervasyonManager.GetRezervasyonById(id);
            rezervasyon.Onaylandi = false;
            _rezervasyonManager.RezervasyonGuncelle(rezervasyon);
            return RedirectToAction("Index", "Rezervasyon", new { area = "Yonetim" });
        }

        public ActionResult Sil(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var rezervasyon = _rezervasyonManager.GetRezervasyonById(id);
            _rezervasyonManager.RezervasyonSil(rezervasyon);
            return RedirectToAction("Index", "Rezervasyon", new { area = "Yonetim" });
        }
    }
}