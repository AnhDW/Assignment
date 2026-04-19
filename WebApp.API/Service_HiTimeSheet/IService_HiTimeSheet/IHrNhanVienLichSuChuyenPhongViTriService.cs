namespace WebApp.API.Service_HiTimeSheet.IService_HiTimeSheet
{
    public interface IHrNhanVienLichSuChuyenPhongViTriService
    {
        Task<bool> CheckLeader(string userCode, DateTime date);
        Task<bool> CheckLeaderAsync(string userCode, DateTime date);
    }
}
