using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class TyLeHoanThanhThangTruocCuaChuyen
{
    public long Id { get; set; }

    public int? Thang { get; set; }

    public int? Nam { get; set; }

    public int? Chuyen { get; set; }

    public int? Tylehoanthanh { get; set; }

    public string? Ngaytao { get; set; }

    public string? Nguoitao { get; set; }
}
