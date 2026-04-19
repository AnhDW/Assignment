using WebApp.API.Dtos;
using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;
using WebApp.API.Helpers;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface IDmCongDoanChuanService
    {
        Task<PagedList<DmCongDoanChuanDto>> GetCongDoanChuan(DmCongDoanChuanParams dmCongDoanChuanParams);
        Task<List<DmCongDoanChuan>> GetByIds(List<string> ids);
        Task<List<DmCongDoanChuanDto>> GetMaCDByCodes(List<string> maCongDoan);
        Task<List<DmCongDoanChuanDto>> GetMaCDByCodes(string maCongDoan);
        Task<DmCongDoanChuanDto> GetMaCDByCode(string maCongDoan);
        Task<string> GetTenCongDoanByCode(string maCongDoan);
    }
}
