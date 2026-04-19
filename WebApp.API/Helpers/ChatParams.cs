namespace WebApp.API.Helpers
{
    public class ChatParams : PaginationParams
    {
        public string? UserId { get; set; }
        public string Container { get; set; } = "Unread";
    }
}
