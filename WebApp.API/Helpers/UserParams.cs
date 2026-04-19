namespace WebApp.API.Helpers
{
    public class UserParams : PaginationParams
    {
        public bool IsAll { get; set; } = false;
        public string? Username { get; set; }
        public string? SoThe {  get; set; }
        public int? MaChuyen { get; set; }
        public bool? IsAssigned { get; set; }
        public DateTime? Date { get; set; } = DateTime.Now;
    }
}
