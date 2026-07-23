using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.DataAccessLayer.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("RestoranWebDB")
        {
            Database.SetInitializer<AppDbContext>(new MyInitializer());
        }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }
        public DbSet<Iletisim> Iletisimler { get; set; }
        public DbSet<Hakkimizda> Hakkimizdalar { get; set; }
        public DbSet<Sosyal> Sosyaller { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<OnlineSiparis> OnlineSiparisler { get; set; }
        public DbSet<OnlineSiparisDetay> OnlineSiparisDetaylari { get; set; }
    }
}
