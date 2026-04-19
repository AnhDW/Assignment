using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProNsclChiTietLoi
{
    public long Id { get; set; }

    public string MaLoi { get; set; } = null!;

    public DateTime ThoiGian { get; set; }

    public string? GioLam { get; set; }

    public long? PronsclId { get; set; }

    public long? ProLoiId { get; set; }

    public double? Dx { get; set; }

    public double? Dy { get; set; }

    public bool? IsFront { get; set; }

    public bool? IsInside { get; set; }

    public bool? Warning { get; set; }

    public virtual ProLoi? ProLoi { get; set; }

    public virtual ProNscl? Pronscl { get; set; }
}
