using BMKOtel.Entities;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMKOtel.Data_Access
{
    public class CustomerDataAccess
    {
        private readonly FirebaseClient client;

        public CustomerDataAccess()
        {
            client = FirebaseConfig.GetFirebaseClient();
        }

        public async Task<string> Ekle(Customer Customer)
        {
            var test = await client
    .Child("Customer")
    .OnceAsync<object>();

            MessageBox.Show("Bağlantı OK, kayıt sayısı: " + test.Count);

            try
            {
                var result = await client
                    .Child("Customer")
                    .PostAsync(Customer);

                return result.Key; 
            }
            catch (Exception ex)
            {
                throw new Exception("Müşteri eklenemedi: " + ex.Message);
            }
        }

       
        public async Task<List<Customer>> TumunuGetir()
        {
            try
            {
                var result = await client
                    .Child("Customer")
                    .OnceAsync<Customer>();

                var CustomerList = new List<Customer>();
                foreach (var item in result)
                {
                    var customer = item.Object;
                    customer.TC = item.Key;
                    CustomerList.Add( customer);
                }

                return CustomerList;
            }
            catch (Exception ex)
            {
                throw new Exception("Müşteriler getirilemedi: " + ex.Message);
            }
        }

       
        public async Task<Customer> TcIleAra(string tc)
        {
            try
            {
                var allCustomers = await TumunuGetir();
                return allCustomers.FirstOrDefault(g => g.TC == tc);
            }
            catch
            {
                return null;
            }
        }

        
        public async Task<bool> Sil(string CustomerId)
        {
            try
            {
                await client
                    .Child("Customer")
                    .Child(CustomerId)
                    .DeleteAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

       
        public async Task<bool> Guncelle(Customer customer)
        {
            try
            {
                await client
                    .Child("Customer")
                    .Child(customer.TC)
                    .PutAsync(customer);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Customer>> TumMusterileriGetir()
        {
            try
            {
                var result = await client
                    .Child("Customer")
                    .OnceAsync<Customer>();

                return result.Select(x => x.Object).ToList();
            }
            catch
            {
                return new List<Customer>();
            }
        }

    }
}
    

