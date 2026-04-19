using WebApp.API.Entities_HiTimeSheet;

namespace WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet
{
    public interface IHrNhanVienLichSuChuyenPhongService
    {
        Task<List<HrNhanVienLichSuChuyenPhong>> GetAll();
        Task<List<string>> GetUserCodeByDepartmentAndDate(long departmentId, DateTime date);
        Task<List<string>> GetUserCodeByDepartmentAndDateAsync(long departmentId, DateTime date);
        Task<List<string>> GetUserCodeByDepartmentIdsAndDateAsync(List<long> departmentIds, DateTime date);
        Task<List<string>> GetUserCodeMonth(int month);
        Task<long> GetDepartmentIdByUserCodeAndDate(string userCode, DateTime date);
        Task<long> GetDepartmentIdByUserCodeAndDateAsync(string userCode, DateTime date);
    } 
}
