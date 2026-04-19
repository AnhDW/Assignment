namespace WebApp.API.Entities_HiTimeSheet
{
    public partial class HrNhanVienChamCongHangNgay
    {
        public string SoThe { get; set; } = null!;
        public DateOnly NgayThang { get; set; }
        public string? HoTen { get; set; }
        public DateTime? GioVao { get; set; }
        public DateTime? GioRa { get; set; }
        public string? LeaveCode { get; set; }
        public DateTime? GioVaoChuan { get; set; }
        public DateTime? GioRaChuan { get; set; }
        public decimal? VaoTre { get; set; }
        public decimal? RaSom { get; set; }
        public string? GhiChu { get; set; }
        public string? TinhTrangXetDuyet { get; set; }
        public bool? DaNopGiay { get; set; }
        public string? LinkGiay { get; set; }
        public int? PhongBanId { get; set; }
        public int? TangCa { get; set; }
        public double? Ncn { get; set; }
        public double? Tt7 { get; set; }
        public int? SoPhutNghiGiaiLao { get; set; }
        public DateTime? NgayXacNhan { get; set; }
        public bool? IsXacNhan { get; set; }
        public string? PhanHoi { get; set; }
        public bool? IsYeuCauPhanHoi { get; set; }
        public bool? IsBaoVe { get; set; }
        public bool? IsCa3 { get; set; }
    }
}
