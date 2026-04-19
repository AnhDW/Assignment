namespace WebApp.API.Helpers
{
    public class LineDiagramParams : PaginationParams
    {
        public string? ChuyenId { get; set; }
        public string? TenChuyen {  get; set; }
        public string? SoPhieu {  get; set; }
        public string? MaHang { get; set; }
    }
}
