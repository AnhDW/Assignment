using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class OmmDonHangNhaCungCapTheoItemCumPo
{
    public long Id { get; set; }

    public long? Dhid { get; set; }

    public string? CumPo { get; set; }

    public string? Item { get; set; }

    public long? Nccid { get; set; }

    public virtual OmmDonHang? Dh { get; set; }

    public virtual LibNhaCungCap? Ncc { get; set; }
}
