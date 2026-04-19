using WebApp.API.Dtos_HiPro;
using WebApp.API.Helpers;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface IDmSanPhamService
    {
        Task<PagedList<DmSanPhamDto>> GetAll(DmSanPhamParams dmSanPhamParams);
        Task<DmSanPhamDto> Get(string id);
        Task<long> GetDhIdByProductCode(string productCode);
        
    }
}
