using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class ThongSoDoSp
{
    public long Id { get; set; }

    public string? Note { get; set; }

    public long? ThongSoDoId { get; set; }

    public long? DungSaiId { get; set; }

    public long? ProSanPhamId { get; set; }

    public long? DungSaiIdMax { get; set; }

    public long? QuyCachDoId { get; set; }

    public long? ThongSoDoSpId { get; set; }

    public string? Donvido { get; set; }

    public long? Stt { get; set; }

    public bool? Revised { get; set; }
}
