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
    public class RezervasyonController : Controller
    {
        private readonly RezervasyonManager _rezervasyonManager;
        private readonly SosyalManager _sosyalManager;

        public RezervasyonController()
        {
            var context = new AppDbContext();
            _rezervasyonManager = new RezervasyonManager(
                new GenericRepository<Rezervasyon>(context));
            _sosyalManager = new SosyalManager(
                new GenericRepository<Sosyal>(context));
        }

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Rezervasyon";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            return View();
        }

        [HttpPost]
        public ActionResult Index(Rezervasyon rezervasyon)
        {
            rezervasyon.Onaylandi = false;
            _rezervasyonManager.RezervasyonEkle(rezervasyon);
            return RedirectToAction("Tesekkurler");
        }

        public ActionResult Tesekkurler()
        {
            ViewBag.Title = "Rezervasyon Alındı";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            return View();
        }
    }
}