using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiAndon;

public partial class BangTongQuanNgay
{
    public DateOnly NgayCapNhat { get; set; }

    public long Id { get; set; }

    public long TramId { get; set; }

    public string? TenTram { get; set; }

    public int? Stttram { get; set; }

    public int? MayHu { get; set; }

    public int? CanToTruong { get; set; }

    public int? CanKyThuat { get; set; }

    public int? NangSuat { get; set; }

    public bool? XacNhanMayHu { get; set; }

    public bool? XacNhanToTruong { get; set; }

    public bool? XacNhanKyThuat { get; set; }

    public string? GhiChu { get; set; }

    public int? TrangThai { get; set; }
}
