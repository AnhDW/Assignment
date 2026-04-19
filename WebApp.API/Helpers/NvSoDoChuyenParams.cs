namespace WebApp.API.Helpers
{
    public class NvSoDoChuyenParams : PaginationParams
    {
        public string? MaSanPham {  get; set; }
        public string? Chuyen { get; set; }
        public int? MaChuyen { get; set; }
        public string? TenTram { get; set; }
    }
}
