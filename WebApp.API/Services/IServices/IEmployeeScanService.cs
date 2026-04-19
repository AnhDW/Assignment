using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface IEmployeeScanService
    {
        Task<List<EmployeeScanDto>> GetAll();
        Task<PagedList<EmployeeScanDto>> GetEmployeeScans(EmployeeScanParams employeeScanParams);
        Task<PagedList<EmployeeScanDto>> GetEmployeeScans(EmployeeScanParams employeeScanParams, List<string> userCodes, List<string> userCodesByFromLineCode);
        Task<List<EmployeeScan>> GetEmployeeScans();
        Task<List<EmployeeScan>> GetEmployeeScansByLineAsync(int lineCode, DateTime date);
        Task<List<EmployeeScan>> GetEmployeeScanByUserCodesAndDate(List<string> userCodes, DateTime dateTime);
        Task<List<EmployeeScan>> GetEmployeeScanByUserLineCodesAndDate(List<UserLineCodeDto> userLineCodes, DateTime dateTime);
        Task<List<EmployeeScan>> GetEmployeeScansLeaveTheLineAsync(List<string> userCodes, DateTime dateTime);
        Task<List<EmployeeScan>> GetEmployeeScansJoinTheLineAsync(int lineCode, DateTime dateTime);
        Task<List<EmployeeScan>> GetEmployeeScansByDateAsync(DateTime date);
        Task<EmployeeScan> GetEmployeeScan(long id);
        Task<EmployeeScan> GetEmployeeScanByRecentTimes(string userCode);
        Task<EmployeeScan> GetMinCheckInByUserAndDate(string userCode, int lineCode, DateTime date);
        Task<bool> IsIn(string userCode);
        Task<bool> CheckUserScanTime(string userCode, bool isIn);
        Task<bool> CheckEmployeeScanExists(string userCode, int lineCode, DateTime date);
        void Add(EmployeeScan employeeScan);
        void Update(EmployeeScan employeeScan);
        void Delete(EmployeeScan employeeScan);

        void AddRange(IEnumerable<EmployeeScan> employeeScans);
        void UpdateRange(IEnumerable<EmployeeScan> employeeScans);
        void DeleteRange(IEnumerable<EmployeeScan> employeeScans);
    }
}
