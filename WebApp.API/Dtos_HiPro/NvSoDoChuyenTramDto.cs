using WebApp.API.Entities_HiPro;

namespace WebApp.API.Dtos_HiPro
{
    public class NvSoDoChuyenTramDto
    {
        public Guid Oid { get; set; }
        public int? TongThoiGian { get; set; }
        public string? TenTram { get; set; }
        public Guid? SoDoChuyen { get; set; }
        public bool? IsChon { get; set; }


        public virtual ICollection<NvSoDoChuyenTramCongDoanDto> NvSoDoChuyenTramCongDoans { get; set; } = new List<NvSoDoChuyenTramCongDoanDto>();
        public virtual ICollection<NvSoDoChuyenTramLaoDongDto> NvSoDoChuyenTramLaoDongs { get; set; } = new List<NvSoDoChuyenTramLaoDongDto>();
        public virtual NvSoDoChuyenDto? SoDoChuyenNavigation { get; set; }
    }
}
