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
    public class HakkimizdaController : Controller
    {
        private readonly HakkimizdaManager _hakkimizdaManager;

        public HakkimizdaController()
        {
            var context = new AppDbContext();
            _hakkimizdaManager = new HakkimizdaManager(
                new GenericRepository<Hakkimizda>(context));
        }

        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Hakkımızda Yönetimi";
            var hakkimizda = _hakkimizdaManager.GetAllHakkimizda();
            return View(hakkimizda);
        }

        [HttpGet]
        public ActionResult Ekle()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Yeni İçerik Ekle";
            return View();
        }

        [HttpPost]
        public ActionResult Ekle(Hakkimizda hakkimizda)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _hakkimizdaManager.HakkimizdaEkle(hakkimizda);
            return RedirectToAction("Index", "Hakkimizda", new { area = "Yonetim" });
        }

        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "İçerik Düzenle";
            var hakkimizda = _hakkimizdaManager.GetHakkimizdaById(id);
            return View(hakkimizda);
        }

        [HttpPost]
        public ActionResult Duzenle(Hakkimizda hakkimizda)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _hakkimizdaManager.HakkimizdaGuncelle(hakkimizda);
            return RedirectToAction("Index", "Hakkimizda", new { area = "Yonetim" });
        }

        public ActionResult Sil(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var hakkimizda = _hakkimizdaManager.GetHakkimizdaById(id);
            _hakkimizdaManager.HakkimizdaSil(hakkimizda);
            return RedirectToAction("Index", "Hakkimizda", new { area = "Yonetim" });
        }
    }
}