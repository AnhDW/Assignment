using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class MaHangDaHoanTat
{
    public long Id { get; set; }

    public string? Mahang { get; set; }

    public string? Cumpo { get; set; }

    public long? IdChuyen { get; set; }
}
