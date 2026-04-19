using WebApp.API.Dtos;
using WebApp.API.Entities;

namespace WebApp.API.Services.IServices
{
    public interface IIpLineService
    {
        Task<List<IpLineDto>> GetIpLines();
        Task<IpLine> GetIpLine(int lineCode);
        Task<IpLine> GetIpLine(string ip);
        Task<bool> CheckIpLine(string ip, int lineCode);
        void Add(IpLine ipLine);
        void Update(IpLine ipLine);
        void Delete(IpLine ipLine);
    }
}
