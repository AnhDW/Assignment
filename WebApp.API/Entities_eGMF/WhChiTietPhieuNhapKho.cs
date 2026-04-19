using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class WhChiTietPhieuNhapKho
{
    public long Ctpnkid { get; set; }

    public long? Pnkid { get; set; }

    public string? MaNpl { get; set; }

    public string? TenNpl { get; set; }

    public string? ChungTu { get; set; }

    public string? Lot { get; set; }

    public string? Kho { get; set; }

    public string? Fa { get; set; }

    public float? Pklist { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public float? Thua { get; set; }

    public float? Thieu { get; set; }

    public float? TongGiamDinh { get; set; }

    public long? Ctpgdid { get; set; }

    public string? SoKien { get; set; }

    public virtual WhPhieuNhapKho? Pnk { get; set; }
}
