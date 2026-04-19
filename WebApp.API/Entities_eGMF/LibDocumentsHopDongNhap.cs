using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDocumentsHopDongNhap
{
    public long Tlid { get; set; }

    public string? TenFile { get; set; }

    public string? LoaiFile { get; set; }

    public long? Hdnid { get; set; }

    public string? GhiChu { get; set; }

    public string? DuongDanServer { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual LibHopDongNhap? Hdn { get; set; }
}
