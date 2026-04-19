using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmBangMaHangThanhLyChiTiet
{
    public long ChiTietId { get; set; }

    public long? BangId { get; set; }

    public int? Chuyen { get; set; }

    public string? MaHangPo { get; set; }

    public int? SoLuong { get; set; }

    public DateOnly? NgayXuat { get; set; }

    public DateOnly? NgayHanCuoiGuiThanhLy { get; set; }

    public int? SoNgayConLai { get; set; }

    public DateOnly? NgayGuiThanhLy { get; set; }

    public string CanhBao { get; set; } = null!;

    public DateOnly? NgayGuiVe { get; set; }

    public string? GhiChu { get; set; }

    public virtual OmmBangMaHangThanhLy? Bang { get; set; }
}
