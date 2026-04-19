using WebApp.API.Entities_HiPro;

namespace WebApp.API.Dtos_HiPro
{
    public class NvSoDoChuyenTramCongDoanDto
    {
        public Guid Oid { get; set; }
        public int? ThoiGian { get; set; }
        public Guid? CongDoanChuan { get; set; }
        public Guid? QuiTrinhChiTiet { get; set; }
        public bool? TonChuDong { get; set; }
        public int? TonToiDa { get; set; }
        public virtual DmCongDoanChuanDto? CongDoanChuanNavigation { get; set; }

    }
}
