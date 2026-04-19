using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProRefinalChiTietLoi
{
    public long Id { get; set; }

    public string? MaLoi { get; set; }

    public DateTime? ThoiGian { get; set; }

    public double? Dx { get; set; }

    public double? Dy { get; set; }

    public bool? IsFront { get; set; }

    public bool? IsInside { get; set; }

    public bool? Warning { get; set; }

    public long? ProRefinalId { get; set; }

    public long? ProLoiId { get; set; }

    public virtual ProLoi? ProLoi { get; set; }

    public virtual ProRefinal? ProRefinal { get; set; }
}
