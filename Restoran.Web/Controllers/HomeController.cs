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
    public class HomeController : Controller
    {
        private readonly KategoriManager _kategoriManager;
        private readonly UrunManager _urunManager;
        private readonly HakkimizdaManager _hakkimizdaManager;
        private readonly SosyalManager _sosyalManager;

        public HomeController()
        {
            var context = new AppDbContext();
            _kategoriManager = new KategoriManager(new GenericRepository<Kategori>(context));
            _urunManager = new UrunManager(new GenericRepository<Urun>(context));
            _hakkimizdaManager = new HakkimizdaManager(new GenericRepository<Hakkimizda>(context));
            _sosyalManager = new SosyalManager(new GenericRepository<Sosyal>(context));
        }

        public ActionResult Index()
        {
            // Footer için sosyal medya her sayfada lazım
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            ViewBag.Kategoriler = _kategoriManager.GetAllKategoriler();
            ViewBag.Hakkimizda = _hakkimizdaManager.GetAllHakkimizda();

            // Öne çıkan ürünler — aktif olanlardan ilk 8
            var onecikar = _urunManager.GetAllUrunler()
                .FindAll(x => x.AktifMi == true);
            return View(onecikar);
        }
    }
}