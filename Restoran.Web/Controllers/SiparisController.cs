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
    public class SiparisController : Controller
    {
        private readonly UrunManager _urunManager;
        private readonly OnlineSiparisManager _siparisManager;
        private readonly SosyalManager _sosyalManager;

        public SiparisController()
        {
            var context = new AppDbContext();
            _urunManager = new UrunManager(new GenericRepository<Urun>(context));
            _siparisManager = new OnlineSiparisManager(
                new GenericRepository<OnlineSiparis>(context));
            _sosyalManager = new SosyalManager(new GenericRepository<Sosyal>(context));
        }

        // ── SEPETE EKLE ───────────────────────────────────
        public ActionResult SepeteEkle(int id)
        {
            var urun = _urunManager.GetUrunById(id);
            if (urun == null)
                return RedirectToAction("Index", "Menu");

            // Session'dan sepeti al, yoksa yeni oluştur
            var sepet = Session["Sepet"] as List<SepetItem>
                        ?? new List<SepetItem>();

            // Ürün zaten sepette mi?
            var mevcutItem = sepet.Find(x => x.UrunId == id);
            if (mevcutItem != null)
            {
                mevcutItem.Adet++;
            }
            else
            {
                sepet.Add(new SepetItem
                {
                    UrunId = urun.Id,
                    UrunAdi = urun.UrunAdi,
                    UrunResim = urun.UrunResim,
                    Fiyat = urun.Fiyat,
                    Adet = 1
                });
            }

            Session["Sepet"] = sepet;
            return RedirectToAction("Sepet");
        }

        // ── SEPETTEN ÇIKAR ────────────────────────────────
        public ActionResult SepettenCikar(int id)
        {
            var sepet = Session["Sepet"] as List<SepetItem>;
            if (sepet != null)
            {
                var item = sepet.Find(x => x.UrunId == id);
                if (item != null) sepet.Remove(item);
                Session["Sepet"] = sepet;
            }
            return RedirectToAction("Sepet");
        }

        // ── ADET GÜNCELLE ─────────────────────────────────
        public ActionResult AdetGuncelle(int id, int adet)
        {
            var sepet = Session["Sepet"] as List<SepetItem>;
            if (sepet != null)
            {
                var item = sepet.Find(x => x.UrunId == id);
                if (item != null)
                {
                    if (adet <= 0) sepet.Remove(item);
                    else item.Adet = adet;
                }
                Session["Sepet"] = sepet;
            }
            return RedirectToAction("Sepet");
        }

        // ── SEPET SAYFASI ─────────────────────────────────
        public ActionResult Sepet()
        {
            ViewBag.Title = "Sepetim";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            var sepet = Session["Sepet"] as List<SepetItem>
                        ?? new List<SepetItem>();
            return View(sepet);
        }

        // ── SİPARİŞ VER GET ───────────────────────────────
        [HttpGet]
        public ActionResult SiparisVer()
        {
            var sepet = Session["Sepet"] as List<SepetItem>;
            if (sepet == null || sepet.Count == 0)
                return RedirectToAction("Sepet");

            ViewBag.Title = "Sipariş Ver";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            return View();
        }

        // ── SİPARİŞ VER POST ──────────────────────────────
        [HttpPost]
        public ActionResult SiparisVer(OnlineSiparis siparis)
        {
            var sepet = Session["Sepet"] as List<SepetItem>;
            if (sepet == null || sepet.Count == 0)
                return RedirectToAction("Sepet");

            siparis.SiparisTarihi = DateTime.Now;
            siparis.Durum = "Bekliyor";

            decimal toplam = 0;
            siparis.SiparisDetaylari = new List<OnlineSiparisDetay>();

            foreach (var item in sepet)
            {
                siparis.SiparisDetaylari.Add(new OnlineSiparisDetay
                {
                    UrunId = item.UrunId,
                    Adet = item.Adet,
                    BirimFiyat = item.Fiyat
                });
                toplam += item.Toplam;
            }

            siparis.ToplamTutar = toplam;
            _siparisManager.SiparisEkle(siparis);

            // Sepeti temizle
            Session["Sepet"] = null;

            return RedirectToAction("Tesekkurler");
        }

        // ── TEŞEKKÜRLER ───────────────────────────────────
        public ActionResult Tesekkurler()
        {
            ViewBag.Title = "Siparişiniz Alındı";
            ViewBag.Sosyaller = _sosyalManager.GetAllSosyaller();
            return View();
        }
    }
}