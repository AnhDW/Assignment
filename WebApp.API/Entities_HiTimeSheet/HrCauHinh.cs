using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrCauHinh
{
    public int Id { get; set; }

    public int? SoPhutCoTheVaoTre { get; set; }

    public int? SoPhutCoTheRaSom { get; set; }

    public bool? IsAuToFix { get; set; }

    public int? SoPhutCho { get; set; }

    public DateTime? ThoiGianGuiMail { get; set; }
}
