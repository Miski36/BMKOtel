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
    public class UserDataAccess
    {
        private readonly FirebaseClient client;

        public UserDataAccess()
        {
            client = FirebaseConfig.GetFirebaseClient();
        }

        // KULLANICI GİRİŞ KONTROL
        public async Task<User> GirisKontrol(string kullaniciAdi, string sifre)
        {
            try
            {
                // 1. FirebaseClient'i al
                var client = FirebaseConfig.GetFirebaseClient();

                // 2. "Users" tablosundaki tüm kullanıcıları getir
                var result = await client
                    .Child("Users")          
                    .OnceAsync<User>();      

                // 3. Her kullanıcıyı kontrol et
                foreach (var item in result)
                {
                    var user = item.Object;  // Kullanıcı bilgilerini al

                    // 4. Kullanıcı adı ve şifre eşleşiyor mu kontrol et
                    if (user.KullaniciAdi == kullaniciAdi && user.Sifre == sifre)
                    {
                        user.KullaniciAdi = item.Key;  // Firebase'in verdiği ID'yi ata
                        return user;         // Kullanıcıyı döndür
                    }
                }

                // 5. Hiç eşleşme yoksa null döndür
                return null;
            }
            catch
            {
                return null;
            }
        }
        

        // YENİ KULLANICI EKLE
        public async Task<bool> KullaniciEkle(User user)
        {
            try
            {
                await client
                    .Child("Users")
                    .PostAsync(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // KULLANICI ADI KONTROL
        public async Task<bool> KullaniciAdiKontrol(string kullaniciAdi)
        {
            try
            {
                var result = await client
                    .Child("Users")
                    .OnceAsync<User>();

                return result.Any(u => u.Object.KullaniciAdi == kullaniciAdi);
            }
            catch
            {
                return false;
            }
        }
    }
}



