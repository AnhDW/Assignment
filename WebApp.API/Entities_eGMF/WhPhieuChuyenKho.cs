using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhPhieuChuyenKho
{
    public long LenhId { get; set; }

    public long? TuKho { get; set; }

    public long? DenKho { get; set; }

    public string? NguoiLap { get; set; }

    public DateTime? NgayLap { get; set; }

    public string? GhiChu { get; set; }

    public bool? TinhTrang { get; set; }

    public bool? DaLayDuLieu { get; set; }

    public virtual ICollection<WhPhieuChuyenKhoChiTiet> WhPhieuChuyenKhoChiTiets { get; set; } = new List<WhPhieuChuyenKhoChiTiet>();
}
