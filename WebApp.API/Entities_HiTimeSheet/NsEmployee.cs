using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class NsEmployee
{
    public long Id { get; set; }

    public string? EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public long? Nationality { get; set; }

    public DateOnly? Birthday { get; set; }

    public string? Gender { get; set; }

    public string? MaritalStatus { get; set; }

    public string? SsnNum { get; set; }

    public string? NicNum { get; set; }

    public string? OtherId { get; set; }

    public string? DrivingLicense { get; set; }

    public DateOnly? DrivingLicenseExpDate { get; set; }

    public long? EmploymentStatus { get; set; }

    public long? JobTitle { get; set; }

    public long? PayGrade { get; set; }

    public string? WorkStationId { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }

    public long? Province { get; set; }

    public string? PostalCode { get; set; }

    public string? HomePhone { get; set; }

    public string? MobilePhone { get; set; }

    public string? WorkPhone { get; set; }

    public string? WorkEmail { get; set; }

    public string? PrivateEmail { get; set; }

    public DateOnly? JoinedDate { get; set; }

    public DateOnly? ConfirmationDate { get; set; }

    public long? Supervisor { get; set; }

    public string? IndirectSupervisors { get; set; }

    public int GroupId { get; set; }

    public long? Department { get; set; }

    public string? Seniority { get; set; }

    public DateOnly? QuitDate { get; set; }

    public string? Shift { get; set; }

    public string? Custom4 { get; set; }

    public string? Custom5 { get; set; }

    public string? Custom6 { get; set; }

    public string? Custom7 { get; set; }

    public string? Custom8 { get; set; }

    public string? Custom9 { get; set; }

    public string? Custom10 { get; set; }

    public DateOnly? TerminationDate { get; set; }

    public string? Notes { get; set; }

    public string? Status { get; set; }

    public long? Ethnicity { get; set; }

    public long? ImmigrationStatus { get; set; }

    public long? Approver1 { get; set; }

    public long? Approver2 { get; set; }

    public long? Approver3 { get; set; }

    public int? BranchId { get; set; }

    public int? SubBranchId { get; set; }
}
