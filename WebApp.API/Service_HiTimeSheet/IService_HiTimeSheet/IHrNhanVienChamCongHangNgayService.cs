using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Helpers;

namespace WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet
{
    public interface IHrNhanVienChamCongHangNgayService
    {
        Task<List<HrNhanVienChamCongHangNgay>> GetAllAsync(DateOnly date, int pageNumber, int pageSize);
        Task<List<HrNhanVienChamCongHangNgay>> GetLdvAsync(DateOnly date, long maPb);
        Task<List<HrNhanVienChamCongHangNgay>> GetLdvAsync(List<string> userCodes, DateOnly date);
        Task<PagedList<HrNhanVienChamCongHangNgay>> GetAllAsync(HrNhanVienChamCongHangNgayParams leaveParams);
        Task<HrNhanVienChamCongHangNgay> GetAsync(string userCode, DateOnly date);
    }
}
