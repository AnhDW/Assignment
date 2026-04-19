using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface IDmChuyenService
    {
        Task<PagedList<DmChuyenDto>> GetChuyens(DmChuyenParams dmChuyenParams);
        Task<List<DmChuyenDto>> GetChuyens();
        Task<DmChuyen> GetChuyen(string id);
        Task<DmChuyen> GetChuyenByCode(int lineCode);
        Task<DmChuyen> GetChuyenByCodeAsync(int lineCode);
        Task<List<DmChuyenDto>> GetChuyenByLaoDong(string soThe);
    }
}
