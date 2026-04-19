using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibDocumentsHopDongXuat
{
    public long Tlid { get; set; }

    public string? TenFile { get; set; }

    public string? LoaiFile { get; set; }

    public long? Hdxid { get; set; }

    public string? GhiChu { get; set; }

    public string? DuongDanServer { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual LibHopDongXuat? Hdx { get; set; }
}
