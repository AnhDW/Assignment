namespace WebApp.API.Helpers
{
    public class HrNhanVienChamCongHangNgayParams : PaginationParams
    {
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public string? UserCode { get; set; }
    }
}
