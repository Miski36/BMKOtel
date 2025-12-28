using BMKOtel.Entities;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMKOtel.Data_Access
{
        public class RoomDataAccess
    {
        private readonly FirebaseClient client;

        public RoomDataAccess()
        {
            client = FirebaseConfig.GetFirebaseClient();
        }

        // ODA EKLE
        public async Task<bool> OdaEkle(Room room)
        {
            try
            {
                await client
                    .Child("Rooms")
                    .Child(room.OdaNo)
                    .PutAsync(room);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ODA SİL
        public async Task<bool> OdaSil(string odaNo)
        {
            try
            {
                await client
                    .Child("Rooms")
                    .Child(odaNo)
                    .DeleteAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // TÜM ODALARI GETİR
        public async Task<List<Room>> TumOdalariGetir()
        {
            try
            {
                var result = await client
                    .Child("Rooms")
                    .OnceAsync<Room>();

                return result.Select(item => item.Object).ToList();
            }
            catch
            {
                return new List<Room>();
            }
        }

        // ODA NO'YA GÖRE GETİR
        public async Task<Room> OdaGetir(string odaNo)
        {
            try
            {
                var room = await client
                    .Child("Rooms")
                    .Child(odaNo)
                    .OnceSingleAsync<Room>();
                return room;
            }
            catch
            {
                return null;
            }
        }

        // ODA DURUMU GÜNCELLE
        public async Task<bool> OdaDurumGuncelle(string odaNo, bool durum)
        {
            try
            {
                var room = await OdaGetir(odaNo);
                if (room != null)
                {
                    room.OdaDurumu = durum;
                    await OdaEkle(room);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        internal async Task<bool> OdaGuncelle(Room room)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> Guncelle(Room room)
        {
            try
            {
                await client
                    .Child("Rooms")
                    .Child(room.OdaNo)
                    .PutAsync(room);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
    

