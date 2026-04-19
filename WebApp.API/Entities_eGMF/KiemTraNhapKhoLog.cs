using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class KiemTraNhapKhoLog
{
    public long Id { get; set; }

    public long? Bcid { get; set; }

    public long? ChuyenId { get; set; }

    public string? Cumpo { get; set; }

    public long? Dhid { get; set; }

    public int? SoLuong { get; set; }

    public int? SoLuongNhapKho { get; set; }

    public int? SoLuongMayRaPos { get; set; }

    public int? MayRaLuyKeTemSize { get; set; }

    public int? MayRaLuyKe { get; set; }

    public DateTime? NgayQuet { get; set; }
}
