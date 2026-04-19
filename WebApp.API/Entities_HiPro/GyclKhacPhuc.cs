using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class GyclKhacPhuc
{
    public long Id { get; set; }

    public int? CumId { get; set; }

    public string? TenCum { get; set; }

    public string? GopY { get; set; }

    public string? KetQua { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? UserId { get; set; }

    public DateTime? NgayTao { get; set; }

    public long? ProGopychatLuongId { get; set; }

    public long? ThuVienLoiId { get; set; }

    public long? KhacPhucLoiId { get; set; }

    public virtual KhacPhucLoi? KhacPhucLoi { get; set; }

    public virtual GopYChatLuong? ProGopychatLuong { get; set; }

    public virtual ThuVienLoi? ThuVienLoi { get; set; }
}
