namespace WebApp.API.Entities
{
    public class FeedbackResponse
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int FeedbackId { get; set; }
        public int? ParentResponseId { get; set; }
        public string Content { get; set; }
        public bool IsEdit { get; set; } = false;
        public bool IsAdminResponse { get; set; } = false;
        public bool IsLeaderResponse { get; set; } = false;
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public ApplicationUser User { get; set; }
        public Feedback Feedback { get; set; }
        public FeedbackResponse? ParentResponse { get; set; }
        public List<FeedbackResponse> FeedbackResponses { get; set; } = new List<FeedbackResponse>();
    }
}
