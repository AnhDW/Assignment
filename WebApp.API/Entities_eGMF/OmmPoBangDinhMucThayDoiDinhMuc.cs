using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmPoBangDinhMucThayDoiDinhMuc
{
    public long Id { get; set; }

    public long? Pdmid { get; set; }

    public long? Vtid { get; set; }

    public long? LoaiTangDinhMucId { get; set; }

    public double? DinhMucTang { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public long? TkidNguoiTao { get; set; }

    public DateTime? NgayDuyet { get; set; }

    public long? NguoiDuyet { get; set; }

    public string? TenNguoiDuyet { get; set; }

    public long? TkidNguoiDuyet { get; set; }

    public int? TinhTrang { get; set; }

    public DateTime? NgayTrinhDuyet { get; set; }

    public long? Lcpid { get; set; }

    public string? GhiChuDuyet { get; set; }

    public string? GhiChuTrinh { get; set; }

    public long? Polcpid { get; set; }

    public long? Ctlcpid { get; set; }

    public long? IdChungTu { get; set; }
}
