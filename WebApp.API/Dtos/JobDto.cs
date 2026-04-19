namespace WebApp.API.Dtos
{
    public class JobDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<UserDto> Users { get; set; } = new List<UserDto>();
    }
}
