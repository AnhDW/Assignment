namespace WebApp.API.Dtos
{
    public class SplitProcessByProductivityRequestDto
    {
        public long AssignmentId { get; set; }
        public string SoThe { get; set; }
        public int SanLuongTach { get; set; }
        public DateTime? DateTime { get; set; }
    }
}
