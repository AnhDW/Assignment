using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcTieuChuanKiemSoatBanHanh
{
    public long Idtcksbh { get; set; }

    public bool? Duyet { get; set; }

    public DateTime? NgayDuyet { get; set; }

    public int? LanDuyet { get; set; }

    public long? NguoiDuyet { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public long? TrangThai { get; set; }
}
