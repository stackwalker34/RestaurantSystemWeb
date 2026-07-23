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
    public class IletisimController : Controller
    {
        private readonly IletisimManager _iletisimManager;
        private readonly SosyalManager _sosyalManager;

        public IletisimController()
        {
            var context = new AppDbContext();
            _iletisimManager = new IletisimManager(
                new GenericRepository<Iletisim>(context));
            _sosyalManager = new SosyalManager(
                new GenericRepository<Sosyal>(context));
        }

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "İletişim";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            return View();
        }

        [HttpPost]
        public ActionResult Index(Iletisim iletisim)
        {
            iletisim.GonderimTarihi = DateTime.Now;
            iletisim.Okundu = false;
            _iletisimManager.IletisimEkle(iletisim);
            return RedirectToAction("Tesekkurler");
        }

        public ActionResult Tesekkurler()
        {
            ViewBag.Title = "Mesajınız Alındı";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            return View();
        }
    }
}