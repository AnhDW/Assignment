using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface IDmLaoDongService
    {
        Task<List<DmLaoDong>> GetUsers();
        Task<List<DmLaoDong>> GetUsers(List<string> codes);
        Task<List<DmLaoDong>> GetUsersAsync();
        Task<List<DmLaoDong>> GetUsersAsync(List<string> codes);
        Task<DmLaoDong> GetLaoDongByCode(string code);
        Task<int> GetLineCodeByUserCode(string code);
        Task<bool> CheckUserByCode(string code);
        void AddUser(DmLaoDong user);
        void UpdateUser(DmLaoDong user);
        void UpdateRange(List<DmLaoDong> users);
        Task<bool> UpdateLineAsync(string code, Guid chuyen);
        Task<bool> SaveAllChange();
    }
}
