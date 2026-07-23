using Restoran.BusinessLayer.Concrete;
using Restoran.DataAccessLayer.Concrete;
using Restoran.DataAccessLayer.Context;
using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restoran.Web.Controllers
{
    public class MenuController : Controller
    {
        private readonly UrunManager _urunManager;
        private readonly KategoriManager _kategoriManager;
        private readonly SosyalManager _sosyalManager;

        public MenuController()
        {
            var context = new AppDbContext();
            _urunManager = new UrunManager(new GenericRepository<Urun>(context));
            _kategoriManager = new KategoriManager(new GenericRepository<Kategori>(context));
            _sosyalManager = new SosyalManager(new GenericRepository<Sosyal>(context));
        }

        public ActionResult Index()
        {
            ViewBag.Title = "Menümüz";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            ViewBag.Kategoriler = _kategoriManager.GetAllKategoriler();

            var urunler = _urunManager.GetAllUrunler()
                .FindAll(x => x.AktifMi == true);
            return View(urunler);
        }

        public ActionResult Filtrele(int id)
        {
            ViewBag.Title = "Menümüz";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            ViewBag.Kategoriler = _kategoriManager.GetAllKategoriler();
            ViewBag.SeciliKategori = id;

            var urunler = _urunManager.GetUrunlerByKategori(id);
            return View("Index", urunler);
        }
    }
}