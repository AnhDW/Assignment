
using WebApp.API.Entities_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet
{
    public interface IHrNhanVienService
    {
        Task<long> GetPhongBanByUserCode(string code);
        Task<long> GetPhongBanByUserCodeAsync(string code);
        Task<List<HrNhanVien>> GetUsers();
        Task<List<HrNhanVien>> GetUsersAsync();
        Task<List<string>> GetUserCodesByPhongBanIdAsync(long departmentId);
        Task<List<HrNhanVien>> GetUsersByPhongBanIdNotLeader(long departmentId);
        Task<List<HrNhanVien>> GetByUserCodes(List<string> userCodes);
        Task<HrNhanVien> GetByUserCode(string userCode);
        void Add(HrNhanVien hrNhanVien);
        void Update(HrNhanVien hrNhanVien);
        void Delete(HrNhanVien hrNhanVien);
        Task<bool> SetLeader(List<string> userCodes);
        Task<bool> CheckLeaderAsync(string userCode);
        Task<bool> SaveAllChange();
    }
}
