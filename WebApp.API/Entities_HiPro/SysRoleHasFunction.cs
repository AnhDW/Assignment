using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class SysRoleHasFunction
{
    public long Id { get; set; }

    public bool? Activated { get; set; }

    public long? SysFunctionId { get; set; }

    public string? AuthorityName { get; set; }

    public virtual SysFunction? SysFunction { get; set; }
}
