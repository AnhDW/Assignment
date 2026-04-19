using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLcpDonDatHang
{
    public long DonDatHangId { get; set; }

    public string? SoPhieu { get; set; }

    public long Lcpid { get; set; }

    public string? SoLcp { get; set; }

    public long? Dhid { get; set; }

    public long? ChuyenId { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? Tkid { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? GhiChu { get; set; }

    public string? NhomPo { get; set; }

    public string? LoaiNpl { get; set; }

    public long? Kid { get; set; }

    public DateTime? NgayDuyet { get; set; }

    public long? NguoiDuyet { get; set; }

    public long? TkidDuyet { get; set; }

    public string? TenNguoiDuyet { get; set; }

    public string? TinhTrang { get; set; }

    public byte[]? ChuKyNguoiTao { get; set; }

    public byte[]? ChuKyNguoiDuyet { get; set; }

    public int? Version { get; set; }

    public DateTime? NgayGiaoHang { get; set; }

    public long? Dhbtpid { get; set; }

    public virtual ICollection<MrpLcpDonDatHangKht> MrpLcpDonDatHangKhts { get; set; } = new List<MrpLcpDonDatHangKht>();
}
