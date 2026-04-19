using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface ILogService
    {
        Task<PagedList<LogDto>> GetLogs (LogParams logParams);
        Task<LogDto> GetLog (long id);
        void Add(Log log);
        void Update(Log log);
        void Delete(long id);
    }
}
