using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProCongDoan
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public string? NhomCongDoan { get; set; }

    public long? ProNhomCongDoanId { get; set; }

    public Guid? OidMapping { get; set; }

    public virtual ICollection<ProCheckPoint> ProCheckPoints { get; set; } = new List<ProCheckPoint>();

    public virtual ProNhomCongDoan? ProNhomCongDoan { get; set; }
}
