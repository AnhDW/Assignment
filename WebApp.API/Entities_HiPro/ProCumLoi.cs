using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ProCumLoi
{
    public long Id { get; set; }

    public string? Ten { get; set; }

    public string? Mau { get; set; }

    public long? IsThanhPham { get; set; }

    public virtual ICollection<ProLoi> ProLois { get; set; } = new List<ProLoi>();
}
