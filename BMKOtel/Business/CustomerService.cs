using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BMKOtel.Data_Access;
using BMKOtel.Entities;

namespace BMKOtel.Business
{
    public class CustomerService
    { 
        private readonly CustomerDataAccess customerDataAccess;

        public CustomerService()
        {
            customerDataAccess = new CustomerDataAccess();
        }

        // MÜŞTERİ EKLEME
        public async Task<string> MusteriEkle(Customer customer)
        {
            // VALIDASYON KONTROLLERİ
            if (string.IsNullOrWhiteSpace(customer.Ad))
                throw new ArgumentException("Ad boş olamaz!");

            if (string.IsNullOrWhiteSpace(customer.Soyad))
                throw new ArgumentException("Soyad boş olamaz!");

            if (string.IsNullOrWhiteSpace(customer.TC) || customer.TC.Length != 11)
                throw new ArgumentException("TC 11 haneli olmalıdır!");

            if (customer.GirisTarihi >= customer.CikisTarihi)
                throw new ArgumentException("Çıkış tarihi giriş tarihinden sonra olmalıdır!");

            // TC KONTROLÜ (Aynı TC ile kayıt var mı?)
            var existingGuest = await customerDataAccess.TcIleAra(customer.TC);
            if (existingGuest != null)
                throw new ArgumentException("Bu TC numarası ile kayıtlı müşteri zaten var!");

            return await customerDataAccess.Ekle(customer);
        }

        // MÜŞTERİ LİSTELE
        public async Task<List<Customer>> MusteriListele()
        {
            return await customerDataAccess.TumunuGetir();
        }

        // TC İLE MÜŞTERİ BUL
        public async Task<Customer> TcIleMusteriBul(string tc)
        {
            if (string.IsNullOrWhiteSpace(tc) || tc.Length != 11)
                throw new ArgumentException("Geçerli bir TC giriniz!");

            return await customerDataAccess.TcIleAra(tc);
        }

        // MÜŞTERİ SİL
        public async Task<bool> MusteriSil(string guestId)
        {
            if (string.IsNullOrWhiteSpace(guestId))
                throw new ArgumentException("Müşteri ID boş olamaz!");

            return await customerDataAccess.Sil(guestId);
        }

        // MÜŞTERİ GÜNCELLE
        public async Task<bool> MusteriGuncelle(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.TC))
                throw new ArgumentException("Müşteri ID boş olamaz!");

            return await customerDataAccess.Guncelle(customer);
        }

        // AKTİF MÜŞTERİLERİ GETİR (Otelde kalanlar)
        public async Task<List<Customer>> AktifMusteriler()
        {
            var tumMusteriler = await customerDataAccess.TumunuGetir();
            var bugun = DateTime.Today;

            return tumMusteriler.Where(m =>
                m.CikisTarihi.Date >= bugun &&
                m.GirisTarihi.Date <= bugun).ToList();
        }

        internal static IEnumerable<object> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
    

