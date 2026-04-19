using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProCheckPoint
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public long? ProChuyenId { get; set; }

    public long? ProCongDoanId { get; set; }

    public string? Code { get; set; }

    public string? TenChuyenMay { get; set; }

    public string? Type { get; set; }

    public virtual ProChuyen? ProChuyen { get; set; }

    public virtual ProCongDoan? ProCongDoan { get; set; }

    public virtual ICollection<ProNscl> ProNscls { get; set; } = new List<ProNscl>();

    public virtual ICollection<ProTaiKhoanCheckPoint> ProTaiKhoanCheckPoints { get; set; } = new List<ProTaiKhoanCheckPoint>();
}
