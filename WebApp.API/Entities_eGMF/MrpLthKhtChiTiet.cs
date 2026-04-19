using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLthKhtChiTiet
{
    public long Ctlthid { get; set; }

    public long? Polthid { get; set; }

    public long Ctlcpid { get; set; }

    public long? Polcpid { get; set; }

    public long? Vtid { get; set; }

    public string? MaChungLoai { get; set; }

    public string? Item { get; set; }

    public string? MaMau { get; set; }

    public string? Dvt { get; set; }

    public string? QuyCach { get; set; }

    public string? MatVatTuGhep { get; set; }

    public string? LoaiNpl { get; set; }

    public string? DienGiai { get; set; }

    public string? MauSanPham { get; set; }

    public string? Size { get; set; }

    public float? DinhMuc { get; set; }

    public int? SoLuong { get; set; }

    public float? TieuHao { get; set; }

    public long? IdChungTu { get; set; }

    public string? SoChungTu { get; set; }

    public float? SoLuongChungTu { get; set; }

    public virtual MrpLthKht? Polth { get; set; }
}
