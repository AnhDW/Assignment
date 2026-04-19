using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiPro;

public partial class EmployeeRoleEmployeeRolesEmployeeEmployee
{
    public Guid? Employees { get; set; }

    public Guid? EmployeeRoles { get; set; }

    public Guid Oid { get; set; }

    public int? OptimisticLockField { get; set; }

    public virtual EmployeeRole? EmployeeRolesNavigation { get; set; }

    public virtual Employee? EmployeesNavigation { get; set; }
}
