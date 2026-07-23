namespace Restoran.DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Hakkimizdas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Baslik = c.String(),
                        Icerik = c.String(),
                        Resim = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Iletisims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        Email = c.String(),
                        Konu = c.String(),
                        Mesaj = c.String(),
                        GonderimTarihi = c.DateTime(nullable: false),
                        Okundu = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Kategoris",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        KategoriAdi = c.String(),
                        KategoriResim = c.String(),
                        AktifMi = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Uruns",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UrunAdi = c.String(),
                        UrunAciklama = c.String(),
                        Fiyat = c.Decimal(nullable: false, storeType: "money"),
                        UrunResim = c.String(),
                        AktifMi = c.Boolean(nullable: false),
                        KategoriId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Kategoris", t => t.KategoriId, cascadeDelete: true)
                .Index(t => t.KategoriId);
            
            CreateTable(
                "dbo.Kullanicis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        KullaniciAdi = c.String(),
                        Sifre = c.String(),
                        Rol = c.String(),
                        AktifMi = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.OnlineSiparisDetays",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OnlineSiparisId = c.Int(nullable: false),
                        UrunId = c.Int(nullable: false),
                        Adet = c.Int(nullable: false),
                        BirimFiyat = c.Decimal(nullable: false, storeType: "money"),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.OnlineSiparis", t => t.OnlineSiparisId, cascadeDelete: true)
                .ForeignKey("dbo.Uruns", t => t.UrunId, cascadeDelete: true)
                .Index(t => t.OnlineSiparisId)
                .Index(t => t.UrunId);
            
            CreateTable(
                "dbo.OnlineSiparis",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        Telefon = c.String(),
                        Email = c.String(),
                        Adres = c.String(),
                        SiparisTarihi = c.DateTime(nullable: false),
                        Durum = c.String(),
                        ToplamTutar = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Not = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Rezervasyons",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        Telefon = c.String(),
                        Email = c.String(),
                        KisiSayisi = c.Int(nullable: false),
                        RezervasyonTarihi = c.DateTime(nullable: false),
                        Mesaj = c.String(),
                        Onaylandi = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Sosyals",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Platform = c.String(),
                        Url = c.String(),
                        Ikon = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.OnlineSiparisDetays", "UrunId", "dbo.Uruns");
            DropForeignKey("dbo.OnlineSiparisDetays", "OnlineSiparisId", "dbo.OnlineSiparis");
            DropForeignKey("dbo.Uruns", "KategoriId", "dbo.Kategoris");
            DropIndex("dbo.OnlineSiparisDetays", new[] { "UrunId" });
            DropIndex("dbo.OnlineSiparisDetays", new[] { "OnlineSiparisId" });
            DropIndex("dbo.Uruns", new[] { "KategoriId" });
            DropTable("dbo.Sosyals");
            DropTable("dbo.Rezervasyons");
            DropTable("dbo.OnlineSiparis");
            DropTable("dbo.OnlineSiparisDetays");
            DropTable("dbo.Kullanicis");
            DropTable("dbo.Uruns");
            DropTable("dbo.Kategoris");
            DropTable("dbo.Iletisims");
            DropTable("dbo.Hakkimizdas");
        }
    }
}
