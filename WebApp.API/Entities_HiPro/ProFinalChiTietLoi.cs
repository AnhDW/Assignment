using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProFinalChiTietLoi
{
    public long Id { get; set; }

    public string? MaLoi { get; set; }

    public DateTime? ThoiGian { get; set; }

    public double? Dx { get; set; }

    public double? Dy { get; set; }

    public bool? IsFront { get; set; }

    public bool? IsInside { get; set; }

    public bool? Warning { get; set; }

    public long? ProFinalId { get; set; }

    public long? ProLoiId { get; set; }

    public string? NguoiKiem { get; set; }

    public virtual ProFinal? ProFinal { get; set; }

    public virtual ProLoi? ProLoi { get; set; }
}
