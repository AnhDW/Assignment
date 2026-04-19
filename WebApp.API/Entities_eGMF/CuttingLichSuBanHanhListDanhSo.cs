using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingLichSuBanHanhListDanhSo
{
    public long Id { get; set; }

    public string? MMaHang { get; set; }

    public long? MDhid { get; set; }

    public long? MNhomCatId { get; set; }

    public string? MLoaiNguyenLieu { get; set; }

    public string? MPo { get; set; }

    public string? MMauNuoc { get; set; }

    public bool? MIsGop { get; set; }

    public int? SpinSoLopToiDa { get; set; }

    public string? GlkSize { get; set; }

    public int? SpinSoSanPhamToiDa { get; set; }

    public int? SpinSoSanPhamToiThieu { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? NguoiTao { get; set; }
}
