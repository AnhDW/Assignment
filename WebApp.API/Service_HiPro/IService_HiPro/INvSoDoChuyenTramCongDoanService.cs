using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface INvSoDoChuyenTramCongDoanService
    {
        Task<PagedList<NvSoDoChuyenTramCongDoanDto>> GetAll(NvSoDoChuyenTramCongDoanParams nvSoDoChuyenTramCongDoanParams);
        Task<List<string>> GetProcessCode(string soDoChuyen, string tenTram);
        Task<List<NvSoDoChuyenTramCongDoanDto>> GetByStationId(string stationId);
        Task<List<NvSoDoChuyenTramCongDoan>> GetByStationIds(List<string> stationIds);
        Task<NvSoDoChuyenTramCongDoan> Get(string id);
        Task<NvSoDoChuyenTramCongDoan> Get(string soDoChuyen, string tenTram, string maCongDoan);
        Task<List<NvSoDoChuyenTramCongDoan>> GetByIds(List<string> NvSoDoChuyenTramCongDoanIds);
    }
}
