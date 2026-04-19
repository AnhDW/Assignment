using WebApp.API.Dtos_HiPro;
using WebApp.API.Entities;

namespace WebApp.API.Dtos
{
    public class AssignmentDto
    {
        public long Id { get; set; }
        public int? Stt { get; set; }
        public int? ThuocChuyen { get; set; }
        public string? SdcId { get; set; }
        public string MaSanPham { get; set; }
        public string SoPhieu { get; set; }
        public int? MaChuyen { get; set; }
        public string TenTram { get; set; }
        public string MaCongDoan { get; set; }
        public string? TenCongDoan { get; set; }
        public int? CapBac { get; set; }
        public string SoThe { get; set; }
        public int? ThoiGian { get; set; }
        public int? ThoiGianSauTach { get; set; }
        public int? DinhMucSL { get; set; }
        public int? SanLuongSauTach { get; set; }
        public int SanLuongCaNhan { get; set; } = 0;
        public int TongMayRa { get; set; } = 0;
        public int TachGhep { get; set; } = 0;
        public bool IsDefault { get; set; }
        public bool IsConfirm { get; set; }
        public string? LeaveCode { get; set; }
        public int BoSung { get; set; } = 0;
        public int Status { get; set; } = 0;

        public bool? TonChuDong { get; set; }
        public int? TonToiDa { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime UpdateTime { get; set; } = DateTime.Now;
        public DateTime Date { get; set; }

        public DmChuyenDto? Chuyen { get; set; }
        public UserDto? User { get; set; }

    }
}
