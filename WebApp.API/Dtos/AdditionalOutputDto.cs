using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.API.Dtos
{
    public class AdditionalOutputDto
    {
        public string ProductCode { get; set; }
        public int LineCode { get; set; }
        public DateTime Date { get; set; }
        public int TotalOutput { get; set; }
        public int Quantity { get; set; }
        public bool IsConfirm { get; set; } = false;
        public bool LeaveLock { get; set; }
        public string? QuiTrinhCongNgheId { get; set; }
        public int? SAM { get; set; }
    }
}
