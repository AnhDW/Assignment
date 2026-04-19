namespace WebApp.API.Helpers
{
    public class UserLineParams : PaginationParams
    {
        public string? UserCode { get; set; }
        public int? LineCode { get; set; }
    }
}
