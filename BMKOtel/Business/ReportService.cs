using BMKOtel.Entities;
using BMKOtel.Data_Access;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace BMKOtel.Business
{
    public class ReportService
{
    private readonly CustomerDataAccess customerDataAccess;
    private readonly RoomService roomService = new RoomService();

        public async Task<List<DailyReport>> GunlukRaporGetir(DateTime tarih)
        {
            var odalar = await roomService.OdaListele();

            var rapor = odalar.Select(o => new DailyReport
            {
                OdaNo = o.OdaNo,
                OdaTipi = o.OdaTipi,
                Fiyat = o.Fiyat,
                OdaDurumu = o.OdaDurumu ? "Dolu" : "Boş",
                MusteriAdi = "-",
                Tarih = tarih
            }).ToList();

            return rapor;
        }
    

public ReportService()
    {
        customerDataAccess = new CustomerDataAccess();
    }

    // TÜM MÜŞTERİLER
    public async Task<List<Customer>> TumKayitlar()
    {
        return await customerDataAccess.TumMusterileriGetir();
    }

    // GÜNLÜK RAPOR
    public async Task<List<Customer>> GunlukRapor(DateTime tarih)
    {
        var list = await TumKayitlar();
        return list.Where(x => x.GirisTarihi.Date == tarih.Date).ToList();
    }

    // AYLİK RAPOR
    public async Task<List<Customer>> AylikRapor(int ay, int yil)
    {
        var list = await TumKayitlar();
        return list.Where(x =>
            x.GirisTarihi.Month == ay &&
            x.GirisTarihi.Year == yil
        ).ToList();
    }

    // TARİH ARALIĞI GELİR
    public async Task<decimal> GelirHesapla(DateTime baslangic, DateTime bitis)
    {
        var list = await TumKayitlar();
        return list
            .Where(x => x.GirisTarihi.Date >= baslangic.Date &&
                        x.CikisTarihi.Date <= bitis.Date)
            .Sum(x => x.Fiyat);
    }
}
    }