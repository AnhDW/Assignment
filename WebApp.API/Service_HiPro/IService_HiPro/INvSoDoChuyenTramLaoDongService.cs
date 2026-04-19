using WebApp.API.Dtos_HiPro;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface INvSoDoChuyenTramLaoDongService
    {
        Task<List<NvSoDoChuyenTramLaoDongDto>> GetAll(string soThe);
        Task<List<NvSoDoChuyenTramLaoDongDto>> GetAll();
        Task<List<NvSoDoChuyenTramLaoDongDto>> GetByStationId(string stationId);
        Task<List<string>> GetUserByChuyen(int maChuyen);
        Task<List<string>> GetUserByChuyen(List<int?> maChuyens);
    }
}
