using WebApp.API.Dtos_HiPro;
using WebApp.API.Helpers;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface INvSoDoChuyenTramService
    {
        Task<PagedList<NvSoDoChuyenTramDto>> GetAll(NvSoDoChuyenTramParams nvSoDoChuyenTramParams);
        Task<List<NvSoDoChuyenTramDto>> GetAll(string SoDoChuyenId);
        Task<List<NvSoDoChuyenTramDto>> GetByLineDiagramId(string lineDiagramId);

        Task<NvSoDoChuyenTramDto> Get(string id);
        Task<NvSoDoChuyenTramDto> Get(string sdc, string tenTram);
    }
}
