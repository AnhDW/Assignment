namespace WebApp.API.Entities
{
    public class UserLine
    {
        public int Id { get; set; }
        public string UserCode { get; set; }
        public int? LineCode { get; set; }

        public ApplicationUser User { get; set; }
    }
}
