using WebApp.API.Entities;

namespace WebApp.API.Services.IServices
{
    public interface ILockService
    {
        Task<Lock> GetLock(DateTime date, string userId);
        void Add(Lock lockEntity);
        void Update(Lock lockEntity);
        void Delete(Lock lockEntity);
        Task<bool> CheckLock(DateTime date, string userId);
    }
}
