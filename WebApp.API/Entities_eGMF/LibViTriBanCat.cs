using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibViTriBanCat
{
    public long Id { get; set; }

    public long? NhomCatId { get; set; }

    public string? TenBanCat { get; set; }

    public virtual ICollection<LibViTriBanCatNhanVienTrai> LibViTriBanCatNhanVienTrais { get; set; } = new List<LibViTriBanCatNhanVienTrai>();
}
