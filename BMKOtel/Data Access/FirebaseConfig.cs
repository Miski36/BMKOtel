using Firebase.Database;
using System.Threading.Tasks;

namespace BMKOtel.Data_Access
{
    public static class FirebaseConfig
    {
        private static string firebaseSecret = "5YVwBvq3AWGvALieFLoooOpmRM1CBLIrSxa9ALEr";
        private static string baseURL = "https://bmkotel-cdcb6-default-rtdb.firebaseio.com/";

        private static FirebaseClient firebaseClient;

        public static FirebaseClient GetFirebaseClient()
        {
            if (firebaseClient == null)
            {
                firebaseClient = new FirebaseClient(
                    baseURL,
                    new FirebaseOptions
                    {
                        AuthTokenAsyncFactory = () => Task.FromResult(firebaseSecret)
                    });
            }

            return firebaseClient;
        }
    }
}