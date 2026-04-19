using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoSizeBreakDownGoc
{
    public long Sbdid { get; set; }

    public string? TenSize { get; set; }

    public string? TenMau { get; set; }

    public string? LoaiMau { get; set; }

    public int? SoLuong { get; set; }

    public long? Poid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public string? Gach { get; set; }

    public string? Dan { get; set; }

    public string? Popkl { get; set; }

    public string? CodeMau { get; set; }

    public string? GhiChu { get; set; }

    public DateOnly? NgayXuat { get; set; }

    public string? MauSo { get; set; }
}
