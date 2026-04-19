using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcPhieuKiemTraBoPhan
{
    public long Idphieu { get; set; }

    public string? MaSoPhieu { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public long? NguoiCapNhat { get; set; }

    public long? IdboPhanKiem { get; set; }

    public long? IdnguoiKiem { get; set; }

    public long? IdboPhanDuocKiem { get; set; }

    public string? MoTa { get; set; }

    public long? IdxiNghiep { get; set; }

    public long? IdboPhanXiNghiep { get; set; }

    public DateTime? NgayLap { get; set; }

    public int? TinhTrang { get; set; }

    public int? PhanTramHoanThanh { get; set; }

    public virtual ICollection<TcPhieuKiemTraBoPhanCt> TcPhieuKiemTraBoPhanCts { get; set; } = new List<TcPhieuKiemTraBoPhanCt>();
}
