namespace WebApp.API.Helpers
{
    public class EmployeeScanParams : PaginationParams
    {
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public int? LineCode { get; set; }
        public int? FromLineCode { get; set; }
        public int? ToLineCode { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string? PropertyName { get; set; }
        public bool? Ascending { get; set; }
    }
}
