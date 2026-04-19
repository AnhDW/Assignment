namespace WebApp.API.Dtos_HiPro
{
    public class NvQuiTrinhCongNgheDto
    {
        public Guid Oid { get; set; }
        public Guid? SanPham { get; set; }
        public int? ThoiGianCheTao { get; set; }
        public virtual DmSanPhamDto? SanPhamNavigation { get; set; }
    }
}
