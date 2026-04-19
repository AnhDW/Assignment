namespace WebApp.API.Dtos
{
    public class ExcelAssignmentForSeveralDaysDto
    {
        public long Id { get; set; }
        public DateTime Ngay { get; set; }
        public int? MaChuyen { get; set; }
        public string SoThe { get; set; }
        public int? NangSuat { get; set; }
        public double TongSoGiay { get; set; }
    }
}
