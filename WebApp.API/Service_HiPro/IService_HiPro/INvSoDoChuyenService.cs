using WebApp.API.Dtos_HiPro;
using WebApp.API.Helpers;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface INvSoDoChuyenService
    {
        Task<PagedList<NvSoDoChuyenDto>> GetAll(NvSoDoChuyenParams nvSoDoChuyenParams);
        Task<List<NvSoDoChuyenDto>> GetAll();
        Task<List<NvSoDoChuyenDto>> GetAll(List<string> soPhieus);
        Task<List<string>> GetSoPhieu();
        Task<List<NvSoDoChuyenDto>> GetByChuyen(string chuyen);
        Task<NvSoDoChuyenDto> Get(string id);
        Task<NvSoDoChuyenDto> GetAsync(string id);
        Task<NvSoDoChuyenDto> GetLineDiagram(string id);
    }
}
