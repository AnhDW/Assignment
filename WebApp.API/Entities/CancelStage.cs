namespace WebApp.API.Entities
{
    public class CancelStage
    {
        public int LineCode { get; set; }
        public DateTime Date { get; set; }
        public string ProductCode { get; set; }
        public string StageCode { get; set; }
    }
}
