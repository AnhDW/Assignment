using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcPhieuKiemTraBoPhanCtHinhAnh
{
    public long Idhinh { get; set; }

    public byte[]? FileValue { get; set; }

    public string? GhiChu { get; set; }

    public long? IdphieuCt { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public bool? ViewReport { get; set; }

    public string? LoaiFile { get; set; }

    public string? TenFile { get; set; }

    public string? TenNguoiTao { get; set; }

    public virtual TcPhieuKiemTraBoPhanCt? IdphieuCtNavigation { get; set; }
}
