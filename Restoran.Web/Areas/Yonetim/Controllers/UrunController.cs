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
    public class UrunController : Controller
    {
        private readonly UrunManager _urunManager;
        private readonly KategoriManager _kategoriManager;

        public UrunController()
        {
            var context = new AppDbContext();
            _urunManager = new UrunManager(new GenericRepository<Urun>(context));
            _kategoriManager = new KategoriManager(new GenericRepository<Kategori>(context));
        }

        // ── LİSTELE ──────────────────────────────────────
        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Ürün Yönetimi";
            var urunler = _urunManager.GetAllUrunler();
            return View(urunler);
        }

        // ── EKLE GET ─────────────────────────────────────
        [HttpGet]
        public ActionResult Ekle()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });


            ViewBag.Title = "Yeni Ürün Ekle";
            ViewBag.Kategoriler = new SelectList(
                _kategoriManager.GetAllKategoriler(), "Id", "KategoriAdi");
            return View();
        }

        // ── EKLE POST ────────────────────────────────────
        [HttpPost]
        public ActionResult Ekle(Urun urun)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _urunManager.UrunEkle(urun);
            return RedirectToAction("Index", "Urun", new { area = "Yonetim" });
        }

        // ── DÜZENLE GET ───────────────────────────────────
        [HttpGet]
        public ActionResult Duzenle(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Ürün Düzenle";
            ViewBag.Kategoriler = new SelectList(
                _kategoriManager.GetAllKategoriler(), "Id", "KategoriAdi");

            var urun = _urunManager.GetUrunById(id);
            return View(urun);
        }

        // ── DÜZENLE POST ──────────────────────────────────
        [HttpPost]
        public ActionResult Duzenle(Urun urun)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            _urunManager.UrunGuncelle(urun);
            return RedirectToAction("Index", "Urun", new { area = "Yonetim" });
        }

        // ── SİL ───────────────────────────────────────────
        public ActionResult Sil(int id)
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            var urun = _urunManager.GetUrunById(id);
            _urunManager.UrunSil(urun);
            return RedirectToAction("Index", "Urun", new { area = "Yonetim" });
        }
    }
}