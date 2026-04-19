using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class EmployeeRole
{
    public Guid Oid { get; set; }

    public virtual ICollection<EmployeeRoleEmployeeRolesEmployeeEmployee> EmployeeRoleEmployeeRolesEmployeeEmployees { get; set; } = new List<EmployeeRoleEmployeeRolesEmployeeEmployee>();

    public virtual PermissionPolicyRole OidNavigation { get; set; } = null!;
}
