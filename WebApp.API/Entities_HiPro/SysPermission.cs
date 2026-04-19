using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class SysPermission
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Caption { get; set; }

    public int? Level { get; set; }

    public string? ImageUri { get; set; }

    public string? EventName { get; set; }

    public string? Hotkey { get; set; }

    public virtual ICollection<SysFunction> SysFunctions { get; set; } = new List<SysFunction>();
}
