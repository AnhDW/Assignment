using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmLenhDatFilmKeoChiTiet
{
    public long ChiTietId { get; set; }

    public long? LenhId { get; set; }

    public long? Vtid { get; set; }

    public string? Item { get; set; }

    public string? DienGiai { get; set; }

    public string? Dvt { get; set; }

    public double? DinhMucVien { get; set; }

    public int? SoLuongSanPham { get; set; }

    public double? SoLuongVatTu { get; set; }

    public string? GhiChu { get; set; }

    public double? SoLuongVatTu2 { get; set; }

    public virtual OmmLenhDatFilmKeo? Lenh { get; set; }
}
