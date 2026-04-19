using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class QmHinhAnh
{
    public long Haid { get; set; }

    public byte[]? HinhAnh { get; set; }

    public string? TenFile { get; set; }

    public string? LoaiFile { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public long? Ctlid { get; set; }

    public bool? IsShow { get; set; }
}
