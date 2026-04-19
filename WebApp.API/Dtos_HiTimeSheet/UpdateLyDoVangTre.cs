namespace WebApp.API.Dtos_HiTimeSheet
{
    public class UpdateLyDoVangTre
    {
        public string UserCode { get; set; }
        public DateTime Date { get; set; }
        public string? LeaveCode { get; set; }
        public string? Note { get; set; } = string.Empty;
    }
}
