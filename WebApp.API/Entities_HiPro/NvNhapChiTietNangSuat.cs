using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class NvNhapChiTietNangSuat
{
    public Guid Oid { get; set; }

    public int? IdcheckPoint { get; set; }

    public string? TenCheckPoint { get; set; }

    public double? Sl1 { get; set; }

    public double? Sl2 { get; set; }

    public double? Sl3 { get; set; }

    public double? Sl4 { get; set; }

    public double? Sl5 { get; set; }

    public double? Sl6 { get; set; }

    public double? Sl7 { get; set; }

    public double? Sl8 { get; set; }

    public double? Sl9 { get; set; }

    public double? Sl10 { get; set; }

    public Guid? ChiTietNangSuatMaster { get; set; }

    public int? OptimisticLockField { get; set; }

    public string? Empty { get; set; }

    public virtual NvNhapChiTietNangSuatMaster? ChiTietNangSuatMasterNavigation { get; set; }
}
