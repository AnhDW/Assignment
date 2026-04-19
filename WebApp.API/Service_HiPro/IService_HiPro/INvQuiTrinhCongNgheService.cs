using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities_HiPro;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface INvQuiTrinhCongNgheService
    {
        Task<NvQuiTrinhCongNghe> GetById(string quiTrinhCongNgheId);
    }
}
