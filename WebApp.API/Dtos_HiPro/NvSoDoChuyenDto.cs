namespace WebApp.API.Dtos_HiPro
{
    public class NvSoDoChuyenDto
    {
        public Guid Oid { get; set; }
        public string? SoPhieu { get; set; }
        public Guid? QuiTrinh { get; set; }
        public Guid? Chuyen { get; set; }

        public virtual DmChuyenDto? ChuyenNavigation { get; set; }
        public virtual NvQuiTrinhCongNgheDto? QuiTrinhNavigation { get; set; }
        public virtual List<NvSoDoChuyenTramDto> NvSoDoChuyenTrams { get; set; } = new List<NvSoDoChuyenTramDto>();
    }
}
