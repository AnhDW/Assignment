using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibCumChuyen
{
    public long CumId { get; set; }

    public long? Pxid { get; set; }

    public string? MaCum { get; set; }

    public string? TenCum { get; set; }

    public long? NguoiTao { get; set; }

    public string? TenNguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? Tkid { get; set; }

    public int? Stt { get; set; }

    public virtual ICollection<LibTaiKhoanChuyen> LibTaiKhoanChuyens { get; set; } = new List<LibTaiKhoanChuyen>();

    public virtual ICollection<OmmKeHoachThang> OmmKeHoachThangs { get; set; } = new List<OmmKeHoachThang>();

    public virtual LibPhanXuong? Px { get; set; }
}
