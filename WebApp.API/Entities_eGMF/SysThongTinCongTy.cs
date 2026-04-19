using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class SysThongTinCongTy
{
    public long Scid { get; set; }

    public string? TenCongTy { get; set; }

    public string? DiaChiCongTy { get; set; }

    public byte[]? Logo { get; set; }

    public string? Mst { get; set; }

    public string? TaiKhoanNganHang { get; set; }

    public string? SoTaiKhoan { get; set; }
}
