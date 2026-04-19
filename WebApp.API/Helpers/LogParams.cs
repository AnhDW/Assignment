namespace WebApp.API.Helpers
{
    public class LogParams : PaginationParams
    {
        public string? UserId {  get; set; }
        public string? ActivityLog {  get; set; }
        public List<string> ActivityLogs {  get; set; } = new List<string>();
    }
}
