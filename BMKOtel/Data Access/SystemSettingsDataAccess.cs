using BMKOtel.Entities;
using Firebase.Database;
using Firebase.Database.Query;
using System.Threading.Tasks;

namespace BMKOtel.Data_Access
{
    public class SystemSettingsDataAccess
    {
        private FirebaseClient client;

        public SystemSettingsDataAccess()
        {
            client = FirebaseConfig.GetFirebaseClient();
        }

        // AYARLARI KAYDET
        public async Task Kaydet(SystemSettings settings)
        {
            await client
                .Child("SystemSettings")
                .PutAsync(settings);
        }

        // AYARLARI GETİR
        public async Task<SystemSettings> Getir()
        {
            return await client
                .Child("SystemSettings")
                .OnceSingleAsync<SystemSettings>();
        }
    }
}