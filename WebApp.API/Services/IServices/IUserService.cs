using WebApp.API.Dtos;
using WebApp.API.Entities;
using WebApp.API.Helpers;

namespace WebApp.API.Services.IServices
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsers();
        Task<List<UserDto>> GetUsersAsync();
        Task<List<ApplicationUser>> GetApplicationUsers();
        Task<List<ApplicationUser>> GetApplicationUsersAsync();
        Task<List<ApplicationUser>> GetApplicationUsers(string userName);
        Task<List<ApplicationUser>> GetUsersByLineCode(int lineCode);
        Task<List<ApplicationUser>> GetApplicationUsersByCodes(List<string> codes);
        Task<List<ApplicationUser>> GetApplicationUsersByCodesAsync(List<string> codes);
        Task<PagedList<UserDto>> GetUsers(UserParams userParams);
        Task<PagedList<UserDto>> GetUsers(UserParams userParams, List<string> codes);
        Task<List<UserDto>> GetUsersByCodes(List<string> codes);
        Task<List<string>> GetUserIdsByCodes(List<string> codes);
        Task<ApplicationUser> GetUserByQrCode(string qrCode);
        Task<ApplicationUser> GetUserById(string id);
        Task<ApplicationUser> GetUserByCode(string code);
        Task<ApplicationUser> GetUserByCodeAsync(string code);
        Task<bool> CheckUserByCode(string code);
        void Update(ApplicationUser user);
        Task<bool> UpdateAsync(ApplicationUser user);
        Task<bool> UpdateLineCodeAsync(string userCode, int lineCode);
        Task<bool> SaveAllChange();

    }
}
