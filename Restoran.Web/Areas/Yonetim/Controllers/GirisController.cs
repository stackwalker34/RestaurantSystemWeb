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
    public class GirisController : Controller
    {
        private readonly KullaniciManager _kullaniciManager;

        public GirisController()
        {
            var context = new AppDbContext();
            _kullaniciManager = new KullaniciManager(
                new GenericRepository<Restoran.EntityLayer.Entities.Kullanici>(context));
        }

        [HttpGet]
        public ActionResult Index()
        {
            // Zaten giriş yaptıysa dashboard'a gönder
            if (Session["KullaniciAdi"] != null)
                return RedirectToAction("Index", "Dashboard", new { area = "Yonetim" });

            return View();
        }

        [HttpPost]
        public ActionResult GirisYap(string kullaniciAdi, string sifre)
        {
            var kullanici = _kullaniciManager.GirisYap(kullaniciAdi, sifre);

            if (kullanici == null)
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
                return View("Index");
            }

            Session["KullaniciId"] = kullanici.Id;
            Session["KullaniciAdi"] = kullanici.KullaniciAdi;
            Session["Rol"] = kullanici.Rol;

            return RedirectToAction("Index", "Dashboard", new { area = "Yonetim" });
        }

        public ActionResult Cikis()
        {
            Session.Clear();
            return RedirectToAction("Index", "Giris", new { area = "Yonetim" });
        }
    }
}