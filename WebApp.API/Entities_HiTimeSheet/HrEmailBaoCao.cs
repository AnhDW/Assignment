using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class HrEmailBaoCao
{
    public int Id { get; set; }

    public string? Email { get; set; }

    public int? LoaiBaoCao { get; set; }
}
