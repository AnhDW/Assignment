using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrNhanVien
{
    public long Id { get; set; }

    public string? SoThe { get; set; }

    public string? HoTen { get; set; }

    public DateTime? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public int? PayGrade { get; set; }

    public string? DiaChi { get; set; }

    public string? DienThoai { get; set; }

    public DateTime? NgayVaoLam { get; set; }

    public int? GroupId { get; set; }

    public int? DepartmentId { get; set; }

    public DateTime? NgayNghiViec { get; set; }

    public string? Shift { get; set; }

    public string? NgayKetThuc { get; set; }

    public string? GhiChu { get; set; }

    public string? TrangThai { get; set; }

    public int? BranchId { get; set; }

    public int? SubBranchId { get; set; }

    public long? PhongBanId { get; set; }

    public int? CaCom { get; set; }

    public bool? Ncn { get; set; }

    public bool? Tt7 { get; set; }

    public string? CongViecPhuTrach { get; set; }

    public string? MatKhau { get; set; }

    public bool? KhongChamCong { get; set; }

    public bool? Nct { get; set; }

    public string? MaSoThue { get; set; }

    public double? MucLuongCanBan { get; set; }

    public string? Cmnd { get; set; }

    public string? NgayCapCmnd { get; set; }

    public string? NgayHetHanCmnd { get; set; }

    public string? NoiCap { get; set; }

    public string? SoTaiKhoan { get; set; }

    public string? SoBhxh { get; set; }

    public bool? KiemHoa { get; set; }

    public bool? DuPhong { get; set; }

    public bool? ToTruong { get; set; }
}
