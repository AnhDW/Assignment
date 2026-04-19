namespace WebApp.API.Dtos_HiPro
{
    public class ChuyenByUser
    {
        public string SoDoChuyenId { get; set; }
        public int? MaChuyen { get; set; }
        public string? TenChuyen { get; set; }
        public string? MaHang { get; set; }
        public bool IsActive { get; set; }
    }
}
