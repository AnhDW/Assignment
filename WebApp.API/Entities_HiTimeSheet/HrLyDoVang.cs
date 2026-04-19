using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrLyDoVang
{
    public int Id { get; set; }

    public string LeaveCode { get; set; } = null!;

    public string? LyDoVang { get; set; }

    public int? SoLanMacDinhTrongNam { get; set; }

    public int? SoLanToiDa { get; set; }

    public int? Stt { get; set; }

    public virtual ICollection<HrDonXinNghiPhep2022> HrDonXinNghiPhep2022s { get; set; } = new List<HrDonXinNghiPhep2022>();
}
