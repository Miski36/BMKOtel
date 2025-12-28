using BMKOtel.Entities;
using BMKOtel.Data_Access;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMKOtel.Business
{
    public class RoomService
    {
        private readonly RoomDataAccess roomDataAccess = new RoomDataAccess();
        private readonly bool OdaDurumu;
        //private object room;

        public bool Durum { get; private set; }

        public RoomService()
        {
            roomDataAccess = new RoomDataAccess();
        }

        // ODA EKLE
        public async Task<bool> OdaEkle(Room room)
        {
            if (string.IsNullOrWhiteSpace(room.OdaNo))
                throw new ArgumentException("Oda numarası boş olamaz!");

            if (string.IsNullOrWhiteSpace(room.OdaTipi))
                throw new ArgumentException("Oda tipi boş olamaz!");

            if (room.Fiyat <= 0)
                throw new ArgumentException("Fiyat 0'dan büyük olmalıdır!");

            // Oda numarası kontrolü
            var existingRoom = await roomDataAccess.OdaGetir(room.OdaNo);
            if (existingRoom != null)
                throw new ArgumentException("Bu oda numarası zaten kayıtlı!");

            return await roomDataAccess.OdaEkle(room);
        }

        // ODA SİL
        public async Task<bool> OdaSil(string odaNo)
        {
            if (string.IsNullOrWhiteSpace(odaNo))
                throw new ArgumentException("Oda numarası boş olamaz!");

            return await roomDataAccess.OdaSil(odaNo);
        }

        // TÜM ODALARI GETİR
        public async Task<List<Room>> OdaListele()
        {
            return await roomDataAccess.TumOdalariGetir();
        }

        // BOŞ ODALARI GETİR
        public async Task<List<Room>> BosOdalar()
        {
            var tumOdalar = await roomDataAccess.TumOdalariGetir();
            return tumOdalar.Where(o => OdaDurumu).ToList();
        }

        // DOLU ODALARI GETİR
        public async Task<List<Room>> DoluOdalar()
        {
            var tumOdalar = await roomDataAccess.TumOdalariGetir();
            return tumOdalar.Where(O => OdaDurumu).ToList();
        }

        // ODA DURUMU GÜNCELLE
        public async Task<bool> OdaDurumDegistir(string odaNo, bool yeniDurum)
        {
            if (string.IsNullOrWhiteSpace(odaNo))
                throw new ArgumentException("Oda numarası boş olamaz!");

            return await roomDataAccess.OdaDurumGuncelle(odaNo, yeniDurum);
        }

        // ODA TİPİNE GÖRE FİYAT GETİR
        public async Task<decimal> OdaTipineGoreFiyat(string odaTipi)
        {
            var odalar = await roomDataAccess.TumOdalariGetir();
            var oda = odalar.FirstOrDefault(o => o.OdaTipi == odaTipi);
            return oda?.Fiyat ?? 0;
        }

        public async Task<bool> OdaGuncelle(Room room)
        {
            if (string.IsNullOrWhiteSpace(room.OdaNo))
                throw new Exception("Oda numarası boş olamaz!");

            return await roomDataAccess.Guncelle(room);

        }
    }

}
