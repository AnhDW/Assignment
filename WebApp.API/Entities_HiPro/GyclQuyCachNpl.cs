using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class GyclQuyCachNpl
{
    public long Id { get; set; }

    public string? TenNpl { get; set; }

    public string? NguoiTao { get; set; }

    public DateTime? NgayTao { get; set; }

    public int? UserId { get; set; }

    public bool? YesNo { get; set; }

    public string? NA { get; set; }

    public long? ProGopychatLuongId { get; set; }

    public virtual GopYChatLuong? ProGopychatLuong { get; set; }
}
