using WebApp.API.Dtos_HiTimeSheet;
using WebApp.API.Entities_HiTimeSheet;
using WebApp.API.Helpers;
using static WebApp.API.Entities_HiTimeSheet.HiTimeSheetContext;

namespace WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet
{
    public interface IHrLyDoVangService
    {
        Task<List<LyDoVangTre>> GetLDVT(string maPb, DateTime date);
        Task<List<HrLyDoVangDto>> GetAll();
        Task<HrLyDoVang> Get(int id);
        void Update(string userCode, DateTime date, string leaveCode, string note);
    }
}
