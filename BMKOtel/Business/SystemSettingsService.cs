using BMKOtel.Data_Access;
using BMKOtel.Entities;
using System.Threading.Tasks;

namespace BMKOtel.Business
{
    public class SystemSettingsService
    {
        private SystemSettingsDataAccess da = new SystemSettingsDataAccess();

        public Task Kaydet(SystemSettings settings)
        {
            return da.Kaydet(settings);
        }

        public Task<SystemSettings> Getir()
        {
            return da.Getir();
        }
    }
}