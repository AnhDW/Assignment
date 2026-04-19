using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgPhieuNhapKhoChiTietCurr
{
    public long Ctnkid { get; set; }

    public long? Nkid { get; set; }

    public long? Bcid { get; set; }

    public int? SoLuong { get; set; }

    public string? Dvt { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Rid { get; set; }

    public string? SoRo { get; set; }

    public long? Vtid { get; set; }

    public string? TenViTri { get; set; }

    public string? MoTaViTri { get; set; }

    public string? TenChuyen { get; set; }

    public long? ChuyenId { get; set; }

    public long? Khid { get; set; }

    public virtual OmmPackingListChiTietBarCodeCurr? Bc { get; set; }
}
