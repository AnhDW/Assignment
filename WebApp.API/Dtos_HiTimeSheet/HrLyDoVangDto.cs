namespace WebApp.API.Dtos_HiTimeSheet
{
    public class HrLyDoVangDto
    {
        public int Id { get; set; }

        public string LeaveCode { get; set; } = null!;

        public string? LyDoVang { get; set; }

        public int? SoLanMacDinhTrongNam { get; set; }

        public int? SoLanToiDa { get; set; }

        public int? Stt { get; set; }
    }
}
