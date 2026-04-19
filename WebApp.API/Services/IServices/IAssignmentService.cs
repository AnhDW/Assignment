using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface IAssignmentService
    {
        Task<PagedList<AssignmentDto>> GetAssignments(Assignment1Params assignment1Params);
        Task<List<Assignment>> GetAssignments();
        Task<List<Assignment>> GetAssignmentsForEmployeeScan(string userCode, int lineCode);
        Task<List<Assignment>> GetAssignmentsByOrtherLineAsync(int lineCode, DateTime date);
        Task<List<Assignment>> GetAssignmentsByOrtherLineAsync(string productCode, int lineCode, DateTime date);
        Task<List<Assignment>> GetAssignmentsByDate(DateTime date);
        Task<List<Assignment>> GetAssignmentsThuocChuyen(int lineCode, DateTime date);
        Task<List<Assignment>> GetAssignments(int lineCode, DateTime date);
        Task<List<Assignment>> GetAssignments(DateTime date, string soPhieu);
        Task<List<Assignment>> GetAssignments(string userCode, DateTime dateTime);
        Task<List<Assignment>> GetAssignments(int lineCode, string productCode, DateTime dateTime);
        Task<List<Assignment>> GetAssignmentsAsync(int lineCode, string productCode, DateTime dateTime);
        Task<List<Assignment>> GetAssignments(string userCode, int lineCode, string productCode, DateTime dateTime);
        Task<List<AssignmentDto>> GetAssignmentsForTheDay(Assignment1Params assignment1Params);
        Task<List<AssignmentDto>> GetAssignmentsForSeveralDays(int lineCode, DateTime startDate, DateTime endDate, AssignmentsForSeveralDayParams assignmentParams);
        Task<List<Assignment>> GetAssignmentByTram(string soPhieu, string tenTram, DateTime dateTime);
        Task<List<AssignmentDto>> GetAssignmentByUser(string code);
        Task<Assignment> GetAssignment(long id);
        Task<int> GetAssignmentNotDefault(int lineCode, string tenTram, string productCode, string processCode, DateTime date);
        Task<Assignment> GetAssignmentIsDefault(int lineCode, string tenTram, string productCode, string processCode, DateTime date);
        Task<Assignment> GetAssignmentById(long id);
        Task<Dictionary<DateTime,int>> GetUserWorkTime(string userCode, bool isDefault);
        Task<List<string>> GetUserCodesByAssignment(DateTime date, int lineCode);
        Task<List<string>> GetProductCodeByDate(DateTime date, int lineCode);
        Task<List<string>> GetMigrationUserCode(DateTime date, int lineCode);
        void Add(Assignment assignment);
        void AddRange(List<Assignment> assignments);
        void Update(Assignment assignment);
        void UpdateRange(List<Assignment> assignments);
        Task<bool> UpdateAsync(Assignment assignment);

        void Delete(long id);
        Task<bool> CheckUserAssignment(string userCode, DateTime date);
        Task<bool> CheckUserAssignment(string userCode, int lineCode, DateTime date);
        Task<bool> CheckAssignmentsForTheDay(int maChuyen, string maSanPham, DateTime date);
        Task<bool> CheckAssignmentsUserByDayAsync(string userCode, DateTime date);
        Task<List<Assignment>> GetWorkingPositionByUserCode(string userCode, DateTime date);
        Task<List<Assignment>> GetLoanAssignments(string userCode, DateTime date);
        Task<List<Assignment>> GetLoanAssignments(string userCode, int lineCode, DateTime date);
    }
}
