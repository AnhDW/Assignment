namespace WebApp.API.Dtos
{
    public class AssignRoleRequestDto
    {
        public required string Email { get; set; }
        public string? RoleName { get; set; }
    }
}
