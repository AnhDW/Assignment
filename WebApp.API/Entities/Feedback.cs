using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.API.Entities
{
    public class Feedback
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int LineCode { get; set; }
        public string Content { get; set; }
        public bool IsEdit { get; set; } = false;
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public ApplicationUser User { get; set; }
        public List<FeedbackResponse> FeedbackReponses { get; set; } = new List<FeedbackResponse>();
    }
}
