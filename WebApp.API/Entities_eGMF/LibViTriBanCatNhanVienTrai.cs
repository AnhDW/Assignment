using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class LibViTriBanCatNhanVienTrai
{
    public long Id { get; set; }

    public long? ViTriBanId { get; set; }

    public long? Tkid { get; set; }

    public bool? IsActived { get; set; }

    public virtual LibViTriBanCat? ViTriBan { get; set; }
}
