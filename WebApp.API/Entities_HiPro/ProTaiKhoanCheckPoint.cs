using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProTaiKhoanCheckPoint
{
    public long Id { get; set; }

    public string? TaiKhoan { get; set; }

    public bool? Checked { get; set; }

    public long? ProCheckPointId { get; set; }

    public virtual ProCheckPoint? ProCheckPoint { get; set; }
}
