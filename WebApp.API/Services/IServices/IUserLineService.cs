using Microsoft.AspNetCore.Http;
using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface IUserLineService
    {
        Task<PagedList<UserLineDto>> GetUserLines(UserLineParams userLineParams);
        Task<List<UserLineDto>> GetUserLines(string userCode);
        Task<List<UserLine>> GetUserLines(string userCode, List<int> lineCodes);
        Task<UserLine> GetUserLine(int id);
        Task<UserLine> GetUserLine(string userCode, int? lineCode);
        Task<bool> CheckUserLine(string userCode, int? lineCode);
        Task<List<int>> GetLineCodesByUser(string userCode);
        Task<List<string>> GetUserCodesByLine(int lineCode);
        void Add(UserLine userLine);
        void Update(UserLine userLine);
        void Delete(UserLine userLine);
        void Delete(int id);
    }
}
