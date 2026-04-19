using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class SysFunction
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Caption { get; set; }

    public int? Level { get; set; }

    public string? ImageUri { get; set; }

    public string? EventName { get; set; }

    public string? Hotkey { get; set; }

    public long? SysPermissionId { get; set; }

    public long? SysModuleId { get; set; }

    public virtual SysModule? SysModule { get; set; }

    public virtual SysPermission? SysPermission { get; set; }

    public virtual ICollection<SysRoleHasFunction> SysRoleHasFunctions { get; set; } = new List<SysRoleHasFunction>();
}
