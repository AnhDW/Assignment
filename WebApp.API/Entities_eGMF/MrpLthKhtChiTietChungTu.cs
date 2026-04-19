using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLthKhtChiTietChungTu
{
    public long Id { get; set; }

    public long? ChiTietLcpid { get; set; }

    public long? ChungTuId { get; set; }

    public double? SoLuongPhanBo { get; set; }

    public long? Lcpid { get; set; }

    public long? Vtid { get; set; }

    public long? Polcpid { get; set; }

    public string? Dot { get; set; }

    public long? Lthid { get; set; }

    public long? Polthid { get; set; }

    public long? ChiTietLthid { get; set; }
}
