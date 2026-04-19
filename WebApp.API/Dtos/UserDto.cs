using WebApp.API.Entities;

namespace WebApp.API.Dtos
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Code { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? AvatarUrl { get; set; }
        public IList<string>? Roles { get; set; } = new List<string>();
        public string Position { get; set; } = "Công nhân may";
        public int? LineCode { get; set; }
        public string? LineName { get; set; }
        public bool IsIn { get; set; }
        public string? LeaveCode { get; set; }
        public bool LockLeaveCode { get; set; }
    }
}
