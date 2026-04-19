namespace WebApp.API.Dtos
{
    public class SplitProcessRequestDto
    {
        public long AssignmentId { get; set; }
        public string SoThe {  get; set; }
        public int SoGiayTach { get; set; }
        public DateTime Time { get; set; } = DateTime.Now;
    }
}
