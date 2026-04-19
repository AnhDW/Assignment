using WebApp.API.Dtos;
using WebApp.API.Entities;

namespace WebApp.API.Services.IServices
{
    public interface IAdditionalOutputService
    {
        Task<List<AdditionalOutputDto>> GetAdditionalOutputs();
        Task<List<AdditionalOutput>> AdditionalOutputs();
        Task<List<AdditionalOutput>> GetByLine(int lineCode, DateTime date);
        Task<AdditionalOutput> GetAdditionalOutput(string productCode, int lineCode, DateTime date);
        Task<AdditionalOutput> GetAdditionalOutputAsync(string productCode, int lineCode, DateTime date);
        Task<bool> CheckAdditionalOutput(string productCode, int lineCode, DateTime date);
        Task<bool> CheckIsComfirm(string productCode, int lineCode, DateTime date);
        Task<bool> CheckLeaveLock(string productCode, int lineCode, DateTime date);
        void Add(AdditionalOutput additionalOutput);
        void Update(AdditionalOutput additionalOutput);
        void Delete(AdditionalOutput additionalOutput);
    }
}
