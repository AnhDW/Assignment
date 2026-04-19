using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_eGMF;

public partial class MrpLcpDonDatHangMaster
{
    public long Id { get; set; }

    public long? DonDatHangId { get; set; }

    public long? IdMaster { get; set; }
}
