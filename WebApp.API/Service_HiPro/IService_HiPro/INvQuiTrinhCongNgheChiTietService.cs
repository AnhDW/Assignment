using WebApp.API.Entities_HiPro;

namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface INvQuiTrinhCongNgheChiTietService
    {
        Task<NvQuiTrinhCongNgheChiTiet> GetQuiTrinh(string id);
        string GetDescription(NvQuiTrinhCongNgheChiTiet quiTrinhChiTiet);
        Task<int> GetSTTQuiTrinh(string id);
        Task<int> GetSTTQuiTrinh(string quiTrinh, string congDoanChuan);
        Task<List<NvQuiTrinhCongNgheChiTiet>> GetByQTCN(string qtcnId);
    }
}
