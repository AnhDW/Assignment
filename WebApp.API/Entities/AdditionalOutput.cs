using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.API.Entities
{
    [Table("SanLuongBoSung")]
    public class AdditionalOutput
    {
        [Column("MaSanPham")]
        public string ProductCode { get; set; }
        [Column("MaChuyen")]
        public int LineCode { get; set; }
        public DateTime Date { get; set; }
        [Column("TongMayRa")]
        public int TotalOutput { get; set; }
        [Column("BoSung")]
        public int Quantity { get; set; }
        [Column("XacNhan")]
        public bool IsConfirm { get; set; } = false;
        [Column("KhoaNghiPhep")]
        public bool LeaveLock { get; set; }
        public string? QuiTrinhCongNgheId { get; set; }
        [Column("ThoiGianCheTao")]
        public int? SAM { get; set; }
    }
}
