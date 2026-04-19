using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNhomCatCumChuyen
{
    public long Id { get; set; }

    public long? NhomCatId { get; set; }

    public long? ChuyenId { get; set; }

    public bool? IsActive { get; set; }
}
