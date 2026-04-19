namespace WebApp.API.Dtos
{
    public class CopyAssignmentDto
    {
        public string ProductCode { get; set; }
        public int LineCode { get; set; }
        public DateTime CopyDate { get; set; }
        public DateTime IssueDate { get; set; }
    }
}
