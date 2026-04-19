namespace WebApp.API.Entities
{
    public class LineDiagramSchedule
    {
        public long Id { get; set; }
        public int LineCode { get; set; }
        public string ProductCode { get; set; }
        public string? ProductCodeCluster { get; set; }
        public int DinhMuc {  get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime Date { get; set; } = DateTime.Now.Date;
    }
}
