using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoChiTietSizeBreakDown
{
    public long SbdchiTietId { get; set; }

    public string? TenSize { get; set; }

    public string? TenMau { get; set; }

    public string? LoaiMau { get; set; }

    public int? SoLuong { get; set; }

    public long? Poctid { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual OmmPoChiTiet? Poct { get; set; }
}
