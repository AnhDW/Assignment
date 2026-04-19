namespace WebApp.API.Entities
{
    public class Log
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public string ActivityLog {  get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public ApplicationUser User { get; set; }
    }
}
