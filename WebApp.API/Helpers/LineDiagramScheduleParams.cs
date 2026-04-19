namespace WebApp.API.Helpers
{
    public class LineDiagramScheduleParams : PaginationParams
    {
        public int? LineCode { get; set; }
        public DateTime? Date { get; set; }
    }
}
