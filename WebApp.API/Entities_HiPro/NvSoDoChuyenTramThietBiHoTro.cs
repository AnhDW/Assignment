using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvSoDoChuyenTramThietBiHoTro
{
    public Guid Oid { get; set; }

    public Guid? Tram { get; set; }

    public string? KiHieu { get; set; }

    public Guid? TramXuLy { get; set; }

    public virtual NvSoDoChuyenTram? TramNavigation { get; set; }
}
