namespace WebApp.API.Helpers
{
    public class Assignment1Params : PaginationParams
    {
        public string? MaSanPham { get; set; }
        public string? SoDoChuyen { get; set; }
        public int? MaChuyen { get; set; }
        public string? TenTram { get; set; }
        public string? SoThe { get; set; }
        public string? TenCongDoan { get; set; }
        public bool? IsDefault { get; set; }
        public int? Stt { get; set; }
        public int? CapBac { get; set; }
        public int? ThoiGian { get; set; }
        public DateTime Ngay {  get; set; } = DateTime.Today;

        public bool? IsSplit { get; set; }
    }
}
