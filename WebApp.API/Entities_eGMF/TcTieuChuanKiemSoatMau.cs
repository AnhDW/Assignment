using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class TcTieuChuanKiemSoatMau
{
    public long Idtcks { get; set; }

    public int? Stt { get; set; }

    public long? IdtieuChuan { get; set; }

    public string? NoiDung { get; set; }

    public long? IdloaiTieuChuan { get; set; }

    public float? Diem { get; set; }

    public long? IdboPhanKiem { get; set; }

    public string? GhiChu { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public long? NguoiCapNhat { get; set; }

    public long? Idtcksbh { get; set; }
}
