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
    public class KategoriController : Controller
    {
        private readonly KategoriManager _kategoriManager;

        public KategoriController()
        {
            var context = new AppDbContext();
            _kategoriManager = new KategoriManager(new GenericRepository<Kategori>(context));
        }

        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Kategori Yönetimi";
            var kategoriler = _kategoriManager.GetAllKategoriler();
            return View(kategoriler);
        }

        [HttpGet]
        public ActionResult Ekle()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Yeni Kategori Ekle";
            return View();
        }

        [HttpPost]
        public ActionResult Ekle(Kategori kategori)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _kategoriManager.KategoriEkle(kategori);
            return RedirectToAction("Index", "Kategori", new { area = "Yonetim" });
        }

        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Kategori Düzenle";
            var kategori = _kategoriManager.GetKategoriById(id);
            return View(kategori);
        }

        [HttpPost]
        public ActionResult Duzenle(Kategori kategori)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _kategoriManager.KategoriGuncelle(kategori);
            return RedirectToAction("Index", "Kategori", new { area = "Yonetim" });
        }

        public ActionResult Sil(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var kategori = _kategoriManager.GetKategoriById(id);
            _kategoriManager.KategoriSil(kategori);
            return RedirectToAction("Index", "Kategori", new { area = "Yonetim" });
        }
    }
}