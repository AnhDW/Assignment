using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class DmBacHeSo
{
    public int Id { get; set; }

    public int? Bac { get; set; }

    public double? PhanTramMin { get; set; }

    public double? PhanTramMax { get; set; }

    public double? HeSo { get; set; }
}
