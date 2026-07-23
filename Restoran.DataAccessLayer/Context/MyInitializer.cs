using Restoran.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.DataAccessLayer.Context
{
    public class MyInitializer : CreateDatabaseIfNotExists<AppDbContext>
    {
        protected override void Seed(AppDbContext context)
        {
            // ── Kategoriler ──────────────────────────────
            var kategoriler = new List<Kategori>
{
                new Kategori { KategoriAdi = "Tavuk",          KategoriResim = "tavuk.jpg",         AktifMi = true },
                new Kategori { KategoriAdi = "Kırmızı Et",     KategoriResim = "kirmizi-et.jpg",    AktifMi = true },
                new Kategori { KategoriAdi = "Deniz Ürünleri", KategoriResim = "deniz-urunleri.jpg",AktifMi = true },
                new Kategori { KategoriAdi = "Vejetaryen",     KategoriResim = "vejetaryen.jpg",    AktifMi = true },
                new Kategori { KategoriAdi = "Çorbalar",       KategoriResim = "corba.jpg",         AktifMi = true },
                new Kategori { KategoriAdi = "Taş Fırın",      KategoriResim = "tas-firin.jpg",     AktifMi = true },
                new Kategori { KategoriAdi = "İçecekler",      KategoriResim = "icecek.jpg",        AktifMi = true },
                new Kategori { KategoriAdi = "Salatalar",      KategoriResim = "salata.jpg",        AktifMi = true },
                new Kategori { KategoriAdi = "Tatlılar",       KategoriResim = "tatli.jpg",         AktifMi = true },
            };
            context.Kategoriler.AddRange(kategoriler);
            context.SaveChanges();

            // ── Ürünler ──────────────────────────────────
            var urunler = new List<Urun>
{
    // ── TAVUK (KategoriId = 1) ──────────────────────────
    new Urun {
        UrunAdi = "General Tso Tavuk", Fiyat = 220, AktifMi = true, KategoriId = 1,
        UrunResim = "general-tso.jpg",
        UrunAciklama = "Özel sos ile hazırlanmış",
        UrunHikayesi = "1950'lerde Tayvan asıllı şef Peng Chang-kuei tarafından icat edilen bu yemek, New York'ta popülerleşmiş ve Amerikan-Çin mutfağının simgesi haline gelmiştir. Adını Tayvan'ın milli kahramanı General Tso Tsung-t'ang'dan almaktadır."
    },
    new Urun {
        UrunAdi = "Tavuk Sote", Fiyat = 190, AktifMi = true, KategoriId = 1,
        UrunResim = "tavuk-sote.jpg",
        UrunAciklama = "Taze sebzelerle sote",
        UrunHikayesi = "Fransız mutfağından dünyaya yayılan sote tekniği 18. yüzyılda geliştirilmiştir. 'Sauter' yani 'zıplamak' anlamından gelen bu teknik, yüksek ateşte hızlıca pişirmeyi ifade eder ve sebzelerin tazeliğini korur."
    },
    new Urun {
        UrunAdi = "Izgara Kekikli Tavuk", Fiyat = 200, AktifMi = true, KategoriId = 1,
        UrunResim = "kekikli-tavuk.jpg",
        UrunAciklama = "Taze kekik ile marine edilmiş",
        UrunHikayesi = "Kekik, Akdeniz havzasında binlerce yıldır kullanılan kutsal bir bitkidir. Antik Yunanlılar kekiği cesaretin simgesi olarak görmüş, Roma askerleri güç için kekik banyosu yapmıştır. Anadolu'da ise asırlardır et yemeklerinin vazgeçilmezi olmuştur."
    },
    new Urun {
        UrunAdi = "Kremalı Mantarlı Tavuk", Fiyat = 215, AktifMi = true, KategoriId = 1,
        UrunResim = "kremali-mantartavuk.jpg",
        UrunAciklama = "Kremalı mantar soslu",
        UrunHikayesi = "Fransız klasik mutfağından gelen bu tarif 'à la crème' tekniğiyle hazırlanır. 19. yüzyıl Fransız saray mutfağında geliştirilmiş kremalı soslar, bugün dünya mutfaklarının vazgeçilmezi olmuş ve haute cuisine'in temel taşlarından biri sayılmaktadır."
    },

    // ── KIRMIZI ET (KategoriId = 2) ─────────────────────
    new Urun {
        UrunAdi = "Dana Lokum", Fiyat = 320, AktifMi = true, KategoriId = 2,
        UrunResim = "dana-lokum.jpg",
        UrunAciklama = "Yumuşacık dana eti",
        UrunHikayesi = "Osmanlı saray mutfağının vazgeçilmezleri arasında yer alan dana lokum, sırtın en yumuşak bölgesinden elde edilir. İsmini tatlı lokumun yumuşaklığından alan bu özel kesim, yüzyıllardır Anadolu'nun ziyafet sofralarının baş tacı olmuştur."
    },
    new Urun {
        UrunAdi = "Cafe de Paris Soslu Bonfile", Fiyat = 420, AktifMi = true, KategoriId = 2,
        UrunResim = "bonfile-cdp.jpg",
        UrunAciklama = "Özel Cafe de Paris sosuyla",
        UrunHikayesi = "İsviçre'nin Cenevre şehrinde 1930'larda icat edilen bu sos 20'den fazla baharat ve ot içerir. Cenevre'deki Café de Paris restoranı orijinal tarifi bugün hâlâ sır olarak saklamakta olup dünyanın en gizemli sos tariflerinden biri olma özelliğini korumaktadır."
    },
    new Urun {
        UrunAdi = "Izgara Antrikot", Fiyat = 380, AktifMi = true, KategoriId = 2,
        UrunResim = "antrikot.jpg",
        UrunAciklama = "250gr ızgara antrikot",
        UrunHikayesi = "Antrikot, Fransızca 'entre-côte' yani 'kaburgalar arası' anlamına gelir. 19. yüzyıl Paris bistroların vazgeçilmez menü kalemi olan bu ızgara et, bugün dünya genelinde fine dining restoranların simgesi haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Kuzu İncik", Fiyat = 350, AktifMi = true, KategoriId = 2,
        UrunResim = "kuzu-incik.jpg",
        UrunAciklama = "Fırında yavaş pişirilmiş",
        UrunHikayesi = "Kuzu incik, Anadolu coğrafyasında binlerce yıldır pişirilen kadim bir yemektir. Osmanlı mutfağında 'haşlama' ve 'güveç' yöntemiyle hazırlanan incik, özellikle soğuk kış aylarında ve bayram sofralarında baş köşeyi almıştır."
    },
    new Urun {
        UrunAdi = "Dana Kaburga", Fiyat = 390, AktifMi = true, KategoriId = 2,
        UrunResim = "dana-kaburga.jpg",
        UrunAciklama = "Düşük ısıda uzun süre pişmiş",
        UrunHikayesi = "Uzun ve yavaş pişirme yöntemiyle hazırlanan dana kaburga Amerikan BBQ kültürünün temel taşlarından biridir. Ancak benzer teknikler Osmanlı mutfağında çok daha önce 'tandır' yöntemiyle uygulanmış, etin kemiğinden ayrılıncaya kadar pişirilmesi geleneksel bir usul olarak yüzyıllardır süregelmiştir."
    },
    new Urun {
        UrunAdi = "Sac Kavurma", Fiyat = 270, AktifMi = true, KategoriId = 2,
        UrunResim = "sac-kavurma.jpg",
        UrunAciklama = "Geleneksel sac kavurma",
        UrunHikayesi = "Anadolu'nun dört bir yanında yapılan bu geleneksel yemek, göçebe Türk boylarının açık ateşte et pişirme geleneğinden doğmuştur. İnce demir saclar üzerinde pişirilen et, zamanla Anadolu mutfağının simgesi haline gelmiş ve her bölgede kendine özgü bir yoruma kavuşmuştur."
    },

    // ── DENİZ ÜRÜNLERİ (KategoriId = 3) ────────────────
    new Urun {
        UrunAdi = "Tereyağlı Karides", Fiyat = 280, AktifMi = true, KategoriId = 3,
        UrunResim = "tereyag-karides.jpg",
        UrunAciklama = "Tereyağı sarımsaklı karides",
        UrunHikayesi = "Karides, Akdeniz ve Ege kıyılarında antik çağlardan beri avlanan değerli bir deniz ürünüdür. Tereyağlı pişirme tekniği ise 20. yüzyılda Fransız nouvelle cuisine akımıyla yaygınlaşmış, basit malzemelerin mükemmel uyumunu ortaya koymuştur."
    },
    new Urun {
        UrunAdi = "Izgara Somon", Fiyat = 320, AktifMi = true, KategoriId = 3,
        UrunResim = "izgara-somon.jpg",
        UrunAciklama = "Taze somon fileto ızgara",
        UrunHikayesi = "Somon balığı, Kuzey Avrupa halklarının binlerce yıldır besin kaynağı olmuştur. İskandinav mitolojisinde kutsal sayılan somon, günümüzde dünya genelinde en çok tüketilen balık türlerinden biri olup omega-3 içeriğiyle sağlıklı beslenmenin vazgeçilmezi haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Levrek Izgara", Fiyat = 300, AktifMi = true, KategoriId = 3,
        UrunResim = "levrek-izgara.jpg",
        UrunAciklama = "Taze levrek ızgara",
        UrunHikayesi = "Levrek, Akdeniz mutfağının gözdesine dönüşmüş bu balık Antik Yunan ve Roma döneminden beri sofralardan eksik olmamıştır. Özellikle Ege kıyılarında taze levrek ızgara, zeytinyağı ve limonla birlikte yüzyıllardır balıkçı sofrasının baş tacı olagelmiştir."
    },
    new Urun {
        UrunAdi = "Karides Güveç", Fiyat = 270, AktifMi = true, KategoriId = 3,
        UrunResim = "karides-guvec.jpg",
        UrunAciklama = "Güveçte domates soslu karides",
        UrunHikayesi = "Güveç pişirme yöntemi, Mezopotamya'da yaklaşık 8.000 yıl önce başlamış ve Anadolu üzerinden tüm dünyaya yayılmıştır. Karides güveç ise bu kadim yöntemin Akdeniz deniz ürünleriyle buluşmasıyla doğmuş, toprak kabın eşsiz aromasıyla deniz lezzetlerini taçlandırmıştır."
    },

    // ── VEJETARyen (KategoriId = 4) ─────────────────────
    new Urun {
        UrunAdi = "Mantarlı Risotto", Fiyat = 195, AktifMi = true, KategoriId = 4,
        UrunResim = "mantar-risotto.jpg",
        UrunAciklama = "Karışık mantarlı risotto",
        UrunHikayesi = "Risotto, İtalya'nın Lombardiya bölgesine özgü bir pirinç yemeğidir. 15. yüzyılda Milano'da geliştirilmeye başlanan bu tarif, zamanla İtalyan mutfağının en prestijli yemeklerinden biri olmuş; ustaca karıştırma tekniği ayrı bir sanat olarak kabul görmüştür."
    },
    new Urun {
        UrunAdi = "Trüf Yağlı Makarna", Fiyat = 210, AktifMi = true, KategoriId = 4,
        UrunResim = "truf-makarna.jpg",
        UrunAciklama = "Özel trüf yağı ile",
        UrunHikayesi = "Trüf mantarı, Antik Roma döneminden beri 'yerin elması' olarak bilinen nadir ve değerli bir mantar türüdür. Orta Çağ Avrupa'sında yalnızca zenginlerin sofrasında yerini alan trüf, bugün dünyanın en pahalı gıda maddelerinden biri olmaya devam etmektedir."
    },
    new Urun {
        UrunAdi = "Sebzeli Wok", Fiyat = 175, AktifMi = true, KategoriId = 4,
        UrunResim = "sebzeli-wok.jpg",
        UrunAciklama = "Taze mevsim sebzeleri",
        UrunHikayesi = "Wok pişirme tekniği, yaklaşık 2.000 yıl önce Han Hanedanlığı döneminde Çin'de ortaya çıkmıştır. Yüksek ateşte hızlıca pişirme prensibiyle çalışan bu yöntem, sebzelerin besin değerini ve tazeliğini koruyarak dünya mutfaklarına ilham kaynağı olmuştur."
    },
    new Urun {
        UrunAdi = "Ratatouille", Fiyat = 165, AktifMi = true, KategoriId = 4,
        UrunResim = "ratatouille.jpg",
        UrunAciklama = "Taze Akdeniz sebzelerinin zeytinyağı ile harmanlandığı Fransız klasiği",
        UrunHikayesi = "Ratatouille, 18. yüzyılda Fransa'nın Provence bölgesindeki köylü mutfağından doğmuştur. Başlangıçta yoksul halkın artık sebzelerden yaptığı bu yemek, zamanla Fransız mutfağının uluslararası simgelerinden biri haline gelmiş; 2007 yapımı animasyon filmiyle tüm dünyada yeniden popülerleşmiştir."
    },
    new Urun {
        UrunAdi = "Peynirli Gnocchi", Fiyat = 185, AktifMi = true, KategoriId = 4,
        UrunResim = "peynirli-gnocchi.jpg",
        UrunAciklama = "Özel peynir sosuyla gnocchi",
        UrunHikayesi = "Gnocchi, İtalya'nın en eski makarna türlerinden biridir. Roma İmparatorluğu döneminden bu yana sofralarda yer bulan bu küçük hamur topları, bölgeden bölgeye farklı tariflerle hazırlanmakta olup Kuzey İtalya'da özellikle perşembe geleneksel gnocchi günü olarak kutlanmaktadır."
    },

    // ── ÇORBALAR (KategoriId = 5) ────────────────────────
    new Urun {
        UrunAdi = "Mercimek Çorbası", Fiyat = 85, AktifMi = true, KategoriId = 5,
        UrunResim = "mercimek.jpg",
        UrunAciklama = "Geleneksel kırmızı mercimek",
        UrunHikayesi = "Mercimek, insanlığın bilinen ilk tarım ürünlerinden biridir. Yaklaşık 10.000 yıl önce Anadolu ve Mezopotamya'da yetiştirilmeye başlayan mercimek, Osmanlı mutfağında çorba olarak vazgeçilmez bir yere kavuşmuş ve bugün Türk sofrasının olmazsa olmazı haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Ezogelin Çorbası", Fiyat = 85, AktifMi = true, KategoriId = 5,
        UrunResim = "ezogelin.jpg",
        UrunAciklama = "Nane kırmızıbiber ile",
        UrunHikayesi = "Adını efsanevi Ezo Gelin'den alan bu çorba Gaziantep yöresine özgüdür. Rivayete göre evinden uzakta yaşayan Ezo adlı bir gelinin özlemini gidermek için kendi tarifiyle yaptığı bu çorba, kuşaktan kuşağa aktarılarak Türk mutfağının sevilen simgelerinden biri haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Tavuk Suyu Çorba", Fiyat = 90, AktifMi = true, KategoriId = 5,
        UrunResim = "tavuksuyu.jpg",
        UrunAciklama = "Ev usulü tavuk suyu",
        UrunHikayesi = "Tavuk suyu çorbası, binlerce yıldır şifa kaynağı olarak bilinen kadim bir tariftir. Antik Mısır papirüslerinde 'hastalara iyi gelir' diye geçen bu çorba, modern bilim tarafından da anti-inflamatuar etkileriyle bağışıklık sistemini güçlendirdiği kanıtlanmıştır."
    },
    new Urun {
        UrunAdi = "Kremalı Mantar Çorbası", Fiyat = 95, AktifMi = true, KategoriId = 5,
        UrunResim = "mantar-corba.jpg",
        UrunAciklama = "Taze mantar kremalı",
        UrunHikayesi = "Mantar çorbası, Orta Avrupa mutfağının vazgeçilmezlerinden biridir. Özellikle Fransız ve Belçika mutfaklarında 19. yüzyıldan itibaren kremalı versiyonu yaygınlaşmış; velouté tekniğiyle hazırlanan bu kadifemsi çorba, dünya mutfaklarına ilham olmaya devam etmektedir."
    },
    new Urun {
        UrunAdi = "Domates Çorbası", Fiyat = 85, AktifMi = true, KategoriId = 5,
        UrunResim = "domates-corba.jpg",
        UrunAciklama = "Taze domates sosuyla",
        UrunHikayesi = "Domates, 16. yüzyılda Amerika'dan Avrupa'ya getirilmiştir. Başlangıçta zehirli sanılan bu meyve zamanla mutfakların vazgeçilmezi olmuş; domates çorbası 19. yüzyılda özellikle Amerika'da Campbell's markasıyla simge bir tarife dönüşmüş ve Andy Warhol'un ölümsüz eserine konu olmuştur."
    },

    // ── TAŞ FIRIN (KategoriId = 6) ───────────────────────
    new Urun {
        UrunAdi = "Kuşbaşılı Kaşarlı Pide", Fiyat = 180, AktifMi = true, KategoriId = 6,
        UrunResim = "kusbasi-pide.jpg",
        UrunAciklama = "Kuşbaşı et ve kaşar peyniri",
        UrunHikayesi = "Pide, Anadolu'nun en köklü fırın geleneğinden doğmuştur. Osmanlı döneminde taş fırınlarda pişirilen bu ince hamurlu yemek, Ramazan aylarında özellikle yaygınlaşmış ve her bölgede kendine özgü bir tarife kavuşarak Türk mutfak kültürünün simgesi olmuştur."
    },
    new Urun {
        UrunAdi = "Karışık Pide", Fiyat = 175, AktifMi = true, KategoriId = 6,
        UrunResim = "karisik-pide.jpg",
        UrunAciklama = "Karışık iç malzeme",
        UrunHikayesi = "Karadeniz ve İç Anadolu bölgelerinde yüzyıllardır pişirilen karışık pide, her yörenin kendine has malzemelerini tek bir harikulade tarifin altında birleştirmiştir. Osmanlı saray mutfağında özel pideciler tarafından hazırlanan bu lezzet, bugün de geleneksel usullerle taş fırınlarda hayat bulmaktadır."
    },
    new Urun {
        UrunAdi = "Kavurmalı Pide", Fiyat = 185, AktifMi = true, KategoriId = 6,
        UrunResim = "kavurma-pide.jpg",
        UrunAciklama = "Özel kavurma ile",
        UrunHikayesi = "Kavurma, Anadolu'da kışlık et saklama geleneğinden doğmuştur. Yüzyıllardır Anadolu köylerinde kurban etlerinin bozulmadan saklanması amacıyla yapılan kavurma, zamanla pide ile buluşarak taş fırın kültürünün en sevilen ürünlerinden biri haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Sucuklu Kaşarlı Pide", Fiyat = 165, AktifMi = true, KategoriId = 6,
        UrunResim = "sucuk-pide.jpg",
        UrunAciklama = "Sucuk ve kaşar peyniri",
        UrunHikayesi = "Sucuk, Türk ve Balkan mutfaklarının ortak baharatlanmış et geleneğinden doğmuştur. Osmanlı İmparatorluğu'nun geniş coğrafyasında farklı tariflerle hazırlanan sucuk, taş fırın kültürüyle buluşunca Türk mutfağının en sevilen lezzetlerinden biri haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Pastırmalı Pide", Fiyat = 175, AktifMi = true, KategoriId = 6,
        UrunResim = "pastirma-pide.jpg",
        UrunAciklama = "Pastırma ve yumurta",
        UrunHikayesi = "Pastırma, binlerce yıllık Anadolu et kurutma geleneğinin ürünüdür. Osmanlı saray mutfağında önemli bir yere sahip olan pastırma, özellikle Kayseri'de geleneksel usulle üretilmekte olup kendine özgü baharatlı aromasıyla taş fırın pidelerinin vazgeçilmezi olmuştur."
    },
    new Urun {
        UrunAdi = "Peynirli Pide", Fiyat = 155, AktifMi = true, KategoriId = 6,
        UrunResim = "peynirli-pide.jpg",
        UrunAciklama = "Karışık peynir",
        UrunHikayesi = "Anadolu'da peynir yapımı, MÖ 7000 yıllarına kadar uzanmaktadır. Taş fırınlarda pişen sıcak hamurun içinde eriyen taze peynirin verdiği o eşsiz lezzet, Karadeniz'den Ege'ye farklı peynir çeşitleriyle hazırlanan bölgesel tariflerin ortak paydası haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Yumurtalı Kaşarlı Pide", Fiyat = 160, AktifMi = true, KategoriId = 6,
        UrunResim = "yumurtali-pide.jpg",
        UrunAciklama = "Yumurta ve kaşar peyniri",
        UrunHikayesi = "Yumurta, insanlığın en eski protein kaynaklarından biri olup Anadolu kültüründe bereket ve yenilenmenin sembolü sayılmıştır. Kaşar peyniriyle buluşan yumurtalı pide, sabah sofralarının vazgeçilmezi olmuş ve nesilden nesile aktarılan geleneksel bir tarif olarak yaşamaya devam etmektedir."
    },
    new Urun {
        UrunAdi = "Ispanaklı Peynirli Pide", Fiyat = 160, AktifMi = true, KategoriId = 6,
        UrunResim = "ispanak-pide.jpg",
        UrunAciklama = "Taze ıspanak ve beyaz peynir",
        UrunHikayesi = "Ispanak, Orta Asya kökenli bir sebze olup Osmanlı İmparatorluğu aracılığıyla Avrupa mutfaklarına tanıtılmıştır. Demir ve vitamin açısından zengin olan ıspanak, beyaz peynirle birleşince sağlıklı ve lezzetli bir taş fırın klasiği haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Lahmacun", Fiyat = 185, AktifMi = true, KategoriId = 6,
        UrunResim = "lahmacun.jpg",
        UrunAciklama = "Taş fırında çıtır Lahmacun",
        UrunHikayesi = "Lahmacun, Arapça 'lahm bi ajin' yani 'hamur üzerinde et' sözcüğünden gelir. Güneydoğu Anadolu ve Ortadoğu'da asırlardır yapılan bu ince hamurlu yemek, Osmanlı mutfağı aracılığıyla tüm Türkiye'ye yayılmış ve bugün Türk mutfağının uluslararası elçisi konumuna yükselmiştir."
    },

    // ── İÇECEKLER (KategoriId = 7) ──────────────────────
    new Urun {
        UrunAdi = "Ayran", Fiyat = 65, AktifMi = true, KategoriId = 7,
        UrunResim = "ayran.jpg",
        UrunAciklama = "Köpüklü Açık Ayran",
        UrunHikayesi = "Ayran, Orta Asya Türk boylarının at sütünden yaptıkları kımızdan esinlenerek geliştirildiği düşünülen kadim bir içecektir. Anadolu'da yoğurt kültürüyle birlikte binlerce yıldır üretilen ayran, Türkiye'nin milli içeceği olarak kabul görmekte ve probiyotik içeriğiyle sağlığa olan katkıları modern bilim tarafından da onaylanmaktadır."
    },
    new Urun {
        UrunAdi = "Türk Kahvesi", Fiyat = 75, AktifMi = true, KategoriId = 7,
        UrunResim = "turk-kahvesi.jpg",
        UrunAciklama = "Yeni kavrulmuş, kumda Türk kahvesi",
        UrunHikayesi = "Türk kahvesi 16. yüzyılda Yemen'den Osmanlı İmparatorluğu'na gelmiştir. İstanbul'da açılan dünyanın ilk kahvehaneleriyle birlikte sosyal yaşamın merkezine yerleşen Türk kahvesi, 2013 yılında UNESCO Somut Olmayan Kültürel Miras Listesi'ne alınmış olup 'kahve içmek kırk yıllık hatırdır' atasözüyle kültürümüzde ölümsüzleşmiştir."
    },
    new Urun {
        UrunAdi = "Soda", Fiyat = 75, AktifMi = true, KategoriId = 7,
        UrunResim = "soda.jpg",
        UrunAciklama = "Bol Borlu Beypazarı Soda",
        UrunHikayesi = "Karbonatlı su, 1767 yılında İngiliz kimyacı Joseph Priestley tarafından keşfedilmiştir. Beypazarı sodası ise Ankara'nın Beypazarı ilçesinde çıkan doğal maden suyundan üretilmekte olup yüksek mineral ve bor içeriğiyle diğer maden sularından ayrışmakta, yüzyıllardır şifalı olduğuna inanılmaktadır."
    },

    // ── SALATALAR (KategoriId = 8) ───────────────────────
    new Urun {
        UrunAdi = "Sezar Salata", Fiyat = 145, AktifMi = true, KategoriId = 8,
        UrunResim = "sezar-salata.jpg",
        UrunAciklama = "Klasik sezar sos ve kruton",
        UrunHikayesi = "Sezar Salata, 1924 yılında Meksika'nın Tijuana şehrinde İtalyan asıllı şef Caesar Cardini tarafından icat edilmiştir. 4 Temmuz tatilinde malzemeleri azalan Cardini'nin doğaçlama yaptığı bu salata, kısa sürede tüm dünyanın en sevilen salatası haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Akdeniz Salata", Fiyat = 135, AktifMi = true, KategoriId = 8,
        UrunResim = "akdeniz-salata.jpg",
        UrunAciklama = "Taze Akdeniz malzemeleri",
        UrunHikayesi = "Akdeniz diyeti, binlerce yıllık Yunan, İtalyan ve Türk mutfak geleneğinin ortak mirasından doğmuştur. Zeytinyağı, taze sebzeler ve peynirle hazırlanan bu salata tarzı, UNESCO tarafından insanlığın kültürel mirası olarak tescillenmiş ve dünyanın en sağlıklı beslenme biçimi olarak bilimsel çevrelerce kabul görmüştür."
    },
    new Urun {
        UrunAdi = "Izgara Tavuklu Salata", Fiyat = 155, AktifMi = true, KategoriId = 8,
        UrunResim = "tavuklu-salata.jpg",
        UrunAciklama = "Izgara tavuk ve mevsim yeşillikleri",
        UrunHikayesi = "Izgara tavuklu salata, 1980'lerde yükselen Amerikan sağlıklı beslenme akımıyla birlikte fast food kültürüne alternatif olarak doğmuştur. Protein açısından zengin bu salata, dünya genelinde sporcuların ve sağlıklı yaşam meraklılarının favori öğünü haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Hellim Peynirli Salata", Fiyat = 150, AktifMi = true, KategoriId = 8,
        UrunResim = "hellim-salata.jpg",
        UrunAciklama = "Izgara hellim peynirli",
        UrunHikayesi = "Hellim peyniri, Kıbrıs'a özgü geleneksel bir peynir türüdür. MÖ döneminden bu yana Kıbrıs'ta üretilen bu peynir, yüksek erime noktası sayesinde ızgarada pişirilebilen ender peynirlerden biri olup 2021'de Avrupa Birliği tarafından coğrafi işaret tescili almıştır."
    },
    new Urun {
        UrunAdi = "Avokadolu Yeşil Salata", Fiyat = 145, AktifMi = true, KategoriId = 8,
        UrunResim = "avokado-salata.jpg",
        UrunAciklama = "Taze avokado ve yeşillikler",
        UrunHikayesi = "Avokado, 5.000 yıl önce Orta Amerika'da Aztekler tarafından keşfedilmiştir. Aztek dilinde 'ahuacatl' olarak bilinen bu meyve, İspanyol kaşifler aracılığıyla dünyaya yayılmış ve 20. yüzyılın sonunda sağlıklı yağ içeriğiyle 'süper gıda' statüsüne kavuşmuştur."
    },

    // ── TATLILAR (KategoriId = 9) ────────────────────────
    new Urun {
        UrunAdi = "Fıstıklı Baklava", Fiyat = 120, AktifMi = true, KategoriId = 9,
        UrunResim = "baklava.jpg",
        UrunAciklama = "Antep fıstıklı özel baklava",
        UrunHikayesi = "Baklava, Osmanlı İmparatorluğu'nun saray mutfağında 15. yüzyılda mükemmelleştirilmiştir. Topkapı Sarayı'nda özel olarak hazırlanan baklava, Ramazan aylarında yeniçerilere hediye edilir ve bu tören 'Baklava Alayı' olarak tarihe geçerdi. Gaziantep baklavası 2013'te AB coğrafi işaret tescili almıştır."
    },
    new Urun {
        UrunAdi = "Katmer", Fiyat = 110, AktifMi = true, KategoriId = 9,
        UrunResim = "katmer.jpg",
        UrunAciklama = "Fıstıklı kaymak ile",
        UrunHikayesi = "Katmer, Gaziantep mutfağının en özel tatlılarından biridir. İnce yufka hamurunu tereyağı, antep fıstığı ve kaymakla katlayarak hazırlanan bu tatlı, Gaziantep'e özel coğrafi işaret tescili almış ve şehrin UNESCO Yaratıcı Gastronomi Şehri unvanının simgelerinden biri olmuştur."
    },
    new Urun {
        UrunAdi = "Künefe", Fiyat = 130, AktifMi = true, KategoriId = 9,
        UrunResim = "kunefe.jpg",
        UrunAciklama = "Fıstıklı özel sos",
        UrunHikayesi = "Künefe, Arap ve Osmanlı mutfaklarının kesiştiği noktada doğmuş kadim bir tatlıdır. Hatay'a özgü olduğu düşünülen bu tatlı, tel kadayıf ve tuzsuz peynirin mükemmel uyumuyla asırlardır sofraların yıldızı olmuştur. Hatay Künefecilik geleneği yerel miras olarak koruma altındadır."
    },
    new Urun {
        UrunAdi = "Sütlaç", Fiyat = 95, AktifMi = true, KategoriId = 9,
        UrunResim = "sutlac.jpg",
        UrunAciklama = "Fırınlanmış ev yapımı sütlaç",
        UrunHikayesi = "Sütlaç, dünyanın pek çok kültüründe binlerce yıldır yapılan pirinçli sütlü bir tatlıdır. Osmanlı saray mutfağında 'fırın sütlacı' olarak özel bir yere sahip olan bu tatlı, Topkapı Sarayı'nın mutfak kayıtlarında sıkça geçmekte olup bugün Türk mutfağının en sevilen geleneksel tatlıları arasındadır."
    },
    new Urun {
        UrunAdi = "Kazandibi", Fiyat = 90, AktifMi = true, KategoriId = 9,
        UrunResim = "kazandibi.jpg",
        UrunAciklama = "Geleneksel kazandibi",
        UrunHikayesi = "Kazandibi adını pişirildiği kazanın dibinden almaktadır. Osmanlı saray mutfağında kazanın dibinde kalan yanar tavuk göğsü tatlısının ortaya çıkardığı bu yanık tabaka, zamanla başlı başına bir tarife dönüşmüş ve Türk tatlı kültürünün özgün bir parçası haline gelmiştir."
    },
    new Urun {
        UrunAdi = "Profiterol", Fiyat = 100, AktifMi = true, KategoriId = 9,
        UrunResim = "profiterol.jpg",
        UrunAciklama = "Çikolatalı sos ile profiterol",
        UrunHikayesi = "Profiterol, 16. yüzyılda Fransız saraylarında İtalyan pasta şeflerinin geliştirdiği pâte à choux hamurundan doğmuştur. Çikolata sosu ile servis edilen modern profiterol tarifi ise 19. yüzyıl Paris'inde patisserie kültürünün zirvesini simgelemekte olup bugün dünya genelinde pastane vitrinlerinin vazgeçilmezi olmaya devam etmektedir."
    },
};
            context.Urunler.AddRange(urunler);
            context.SaveChanges();

            // ── Admin Kullanıcı ───────────────────────────
            context.Kullanicilar.Add(new Kullanici
            {
                AdSoyad = "Site Yöneticisi",
                KullaniciAdi = "admin",
                Sifre = "1234",
                Rol = "Admin",
                AktifMi = true
            });
            context.SaveChanges();

            // ── Hakkımızda ────────────────────────────────
            context.Hakkimizdalar.Add(new Hakkimizda
            {
                Baslik = "Biz Kimiz?",
                Icerik = "2010'dan bu yana geleneksel lezzetleri modern dokunuşlarla sunuyoruz.",
                Resim = "hakkimizda.jpg"
            });
            context.SaveChanges();

            // ── Sosyal Medya ──────────────────────────────
            var sosyaller = new List<Sosyal>
            {
                new Sosyal { Platform = "Instagram", Url = "#", Ikon = "fab fa-instagram" },
                new Sosyal { Platform = "Facebook",  Url = "#", Ikon = "fab fa-facebook"  },
                new Sosyal { Platform = "Twitter",   Url = "#", Ikon = "fab fa-twitter"   },
            };
            context.Sosyaller.AddRange(sosyaller);
            context.SaveChanges();

            base.Seed(context);
        }
    }
}
