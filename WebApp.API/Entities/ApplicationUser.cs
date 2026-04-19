using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.API.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Column("SoThe")]
        public string? Code { get; set; }
        [Column("HoTen")]
        public required string FullName { get; set; }
        [Column("AnhDaiDien")]
        public string? AvatarUrl { get; set; }
        public string? QRCode { get; set; }
        public bool IsIn { get; set; }
        public bool Unlock { get; set; }
        public bool LockLeaveCode { get; set; }
        public bool IsEditEmployeeScan { get; set; }
        public int? LineCode { get; set; }
        public int? JobId { get; set; }
        public Job Job { get; set; }

        public List<Chat> SenderList { get; set; } = new();
        public List<Chat> RecipientList { get; set; } = new();

        public List<Feedback> Feedbacks { get; set; } = new List<Feedback>();
        public List<FeedbackResponse> FeedbackResponses { get; set; } = new List<FeedbackResponse>();
        public List<Assignment> Assignments1 { get; set; } = new List<Assignment>();
        public List<Log> Logs { get; set; } = new List<Log>();
        public List<UserLine> UserLines { get; set; } = new List<UserLine>();
        public List<EmployeeScan> EmployeeScans { get; set; } = new List<EmployeeScan>();
        public List<Lock> Locks { get; set; } = new List<Lock>();
    }
}
