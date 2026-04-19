namespace WebApp.API.Service_HiPro.IService_HiPro
{
    public interface IBaoCaoNangSuatNgayService
    {
        Task<int> GetTarget(int? line, DateTime dateTime);
        Task<int> GetProductivity(int? line, DateTime dateTime);
    }
}
