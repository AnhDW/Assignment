namespace WebApp.API.Entities
{
    public class ReportAssignment
    {
        public long Id { get; set; }
        public long AssignmentId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
