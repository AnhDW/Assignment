using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class CuttingKeHoachTuan
{
    public long KeHoachTuanId { get; set; }

    public long? Dhid { get; set; }

    public string? MaHang { get; set; }

    public string? CumPo { get; set; }

    public int? SoLuong { get; set; }

    public int? Cat { get; set; }

    public int? VaoChuyen { get; set; }

    public int? MayRa { get; set; }

    public string? TenChuyen { get; set; }

    public string? GhiChu { get; set; }

    public string? TinhTrang { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public long? NhomCatId { get; set; }

    public int? DinhMuc { get; set; }

    public int? SoVonDongBo { get; set; }

    public int? Loai { get; set; }

    public int? DongBoNpl { get; set; }

    public int? NhapKho { get; set; }

    public int? XuatKho { get; set; }

    public bool? IsCapNhatCat { get; set; }

    public bool? IsCapNhatVaoChuyen { get; set; }

    public bool? IsCapNhatMayRa { get; set; }

    public bool? IsCapNhatDinhMuc { get; set; }
}
