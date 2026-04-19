using WebApp.API.Entities_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet
{
    public interface IHrPhongBanService
    {
        Task<List<HrPhongBan>> GetHrPhongBans();
        Task<HrPhongBan> GetHrPhongBanById(long id);
        Task<HrPhongBan> GetHrPhongBanByIdAsync(long id);
        Task<HrPhongBan> GetHrPhongBanByLineCode(int lineCode);
        Task<HrPhongBan> GetHrPhongBanByLineCodeAsync(int lineCode);
        Task<long> GetHrPhongBanIdByLineCodeAsync(int lineCode);
    }
}
