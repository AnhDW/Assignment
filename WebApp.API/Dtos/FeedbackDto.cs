using WebApp.API.Entities;

namespace WebApp.API.Dtos
{
    public class FeedbackDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public int LineCode { get; set; }
        public string Content { get; set; }
        public bool IsEdit { get; set; } = false;
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public UserDto? User { get; set; }
        public FeedbackResponseDto? AdminResponse { get; set; }
        public FeedbackResponseDto? LeaderResponse { get; set; }
    }
}
