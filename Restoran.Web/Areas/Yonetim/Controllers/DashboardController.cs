using Restoran.BusinessLayer.Concrete;
using Restoran.DataAccessLayer.Concrete;
using Restoran.DataAccessLayer.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restoran.Web.Areas.Yonetim.Controllers
{
    public class DashboardController : Controller
    {
        private readonly KategoriManager _kategoriManager;
        private readonly UrunManager _urunManager;
        private readonly RezervasyonManager _rezervasyonManager;
        private readonly OnlineSiparisManager _siparisManager;
        private readonly IletisimManager _iletisimManager;

        public DashboardController()
        {
            var context = new AppDbContext();
            _kategoriManager = new KategoriManager(new GenericRepository<Restoran.EntityLayer.Entities.Kategori>(context));
            _urunManager = new UrunManager(new GenericRepository<Restoran.EntityLayer.Entities.Urun>(context));
            _rezervasyonManager = new RezervasyonManager(new GenericRepository<Restoran.EntityLayer.Entities.Rezervasyon>(context));
            _siparisManager = new OnlineSiparisManager(new GenericRepository<Restoran.EntityLayer.Entities.OnlineSiparis>(context));
            _iletisimManager = new IletisimManager(new GenericRepository<Restoran.EntityLayer.Entities.Iletisim>(context));
        }

        public ActionResult Index()
        {
            if (Session["KullaniciAdi"] == null)
                return RedirectToAction("Index", "Giris", new { area = "Yonetim" });

            ViewBag.Title = "Dashboard";
            ViewBag.KategoriSayisi = _kategoriManager.GetAllKategoriler().Count;
            ViewBag.UrunSayisi = _urunManager.GetAllUrunler().Count;
            ViewBag.RezervasyonSayisi = _rezervasyonManager.GetOnaylanmamisRezervasyonlar().Count;
            ViewBag.SiparisSayisi = _siparisManager.GetSiparisByDurum("Bekliyor").Count;
            ViewBag.MesajSayisi = _iletisimManager.GetOkunmamisMesajlar().Count;

            return View();
        }
    }
}