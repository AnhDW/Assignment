namespace WebApp.API.Dtos
{
    public class LogDto
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public string ActivityLog { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;

    }
}
