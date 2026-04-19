using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLcpDonDatHangKht
{
    public long Ddhpoid { get; set; }

    public long? DonDatHangId { get; set; }

    public long Polcpid { get; set; }

    public long? Lcpid { get; set; }

    public long? Khtid { get; set; }

    public long? Ctpoid { get; set; }

    public int? SoLuong { get; set; }

    public virtual MrpLcpDonDatHang? DonDatHang { get; set; }

    public virtual ICollection<MrpLcpDonDatHangChitiet> MrpLcpDonDatHangChitiets { get; set; } = new List<MrpLcpDonDatHangChitiet>();

    public virtual ICollection<MrpLcpDonDatHangSize> MrpLcpDonDatHangSizes { get; set; } = new List<MrpLcpDonDatHangSize>();
}
