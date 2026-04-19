using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ChKhaiBaoThoiGianLamViecChuyen
{
    public Guid Oid { get; set; }

    public int? Id { get; set; }

    public DateTime? GioBatDau { get; set; }

    public DateTime? GioKetThuc { get; set; }

    public string? GioLam { get; set; }

    public string? ThoiGian { get; set; }

    public string? CaptionTv { get; set; }

    public string? ThoiGianBatDau { get; set; }

    public string? ThoiGianKetthuc { get; set; }

    public long? SoGiayLamViec { get; set; }

    public string? Chuyen { get; set; }

    public int? OptimisticLockField { get; set; }

    public bool? ThuBay { get; set; }
}
