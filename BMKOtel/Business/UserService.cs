using BMKOtel.Entities;
using BMKOtel.Data_Access;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMKOtel.Business
{
    public class UserService
    {
        private readonly UserDataAccess userDataAccess;

        public UserService()
        {
             userDataAccess = new UserDataAccess();
        }

        // GİRİŞ KONTROL
        public async Task<User> GirisYap(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
                throw new ArgumentException("Kullanıcı adı boş olamaz!");

            if (string.IsNullOrWhiteSpace(sifre))
                throw new ArgumentException("Şifre boş olamaz!");

            return await userDataAccess.GirisKontrol(kullaniciAdi, sifre);
        }

        // YENİ KULLANICI KAYDI
        public async Task<bool> KullaniciKayit(User user)
        {
            if (string.IsNullOrWhiteSpace(user.KullaniciAdi))
                throw new ArgumentException("Kullanıcı adı boş olamaz!");

            if (string.IsNullOrWhiteSpace(user.Sifre) || user.Sifre.Length < 6)
                throw new ArgumentException("Şifre en az 6 karakter olmalıdır!");

            // Kullanıcı adı kontrolü
            bool kullaniciVar = await userDataAccess.KullaniciAdiKontrol(user.KullaniciAdi);
            if (kullaniciVar)
                throw new ArgumentException("Bu kullanıcı adı zaten kullanılıyor!");

            return await userDataAccess.KullaniciEkle(user);
        }
    }
}
    

