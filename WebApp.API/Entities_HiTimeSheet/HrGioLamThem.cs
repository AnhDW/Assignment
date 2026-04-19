using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrGioLamThem
{
    public int Id { get; set; }

    public string? MoTa { get; set; }

    public int? SoPhut { get; set; }

    public virtual ICollection<HrPhieuGioLamThem2023> HrPhieuGioLamThem2023s { get; set; } = new List<HrPhieuGioLamThem2023>();
}
