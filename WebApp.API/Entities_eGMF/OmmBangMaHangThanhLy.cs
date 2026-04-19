using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangMaHangThanhLy
{
    public long BangId { get; set; }

    public DateOnly? ThangSanXuat { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual ICollection<OmmBangMaHangThanhLyChiTiet> OmmBangMaHangThanhLyChiTiets { get; set; } = new List<OmmBangMaHangThanhLyChiTiet>();
}
