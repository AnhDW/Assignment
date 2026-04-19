using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class FgwhPhanQuyenKho
{
    public long Id { get; set; }

    public long? KhoId { get; set; }

    public long? TkidPq { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public virtual LibDanhSachKho? Kho { get; set; }
}
