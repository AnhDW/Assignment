using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibNgayNghi
{
    public int NgayNghiId { get; set; }

    public DateTime? NgayThang { get; set; }

    public bool? IsChecked { get; set; }
}
