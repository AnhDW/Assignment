using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLthMaster
{
    public long Lthid { get; set; }

    public string? SoLth { get; set; }

    public long? NguoiTaoLth { get; set; }

    public string? TenNguoiTaoLth { get; set; }

    public DateTime? NgayTaoLth { get; set; }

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

    public long? TenNguoiDuyet { get; set; }

    public string? TinhTrang { get; set; }

    public byte[]? ChuKyNguoiTao { get; set; }

    public byte[]? ChuKyNguoiDuyet { get; set; }

    public int? Version { get; set; }

    public long? NhomCatId { get; set; }
}
