namespace WebApp.API.Entities
{
    public class Lock
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public bool IsLocked { get; set; }
        public DateTime DateLock { get; set; }
        public ApplicationUser User { get; set; }
    }
}
