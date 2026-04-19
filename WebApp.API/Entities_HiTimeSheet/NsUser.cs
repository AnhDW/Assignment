using System;
using System.Collections.Generic;

namespace WebApp.API.Entities_HiTimeSheet;

public partial class NsUser
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public int? BranchId { get; set; }

    public int? DepartmentId { get; set; }

    public int? PositionId { get; set; }

    public string? PositionCode { get; set; }

    public int? GroupId { get; set; }

    public int? GroupSalaryId { get; set; }

    public string Usercode { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Firstname { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Picture { get; set; }

    public int Sex { get; set; }

    public DateOnly? Birthday { get; set; }

    public decimal? YearOfBirth { get; set; }

    public string? Idnumber { get; set; }

    public string? OldIdnumber { get; set; }

    public DateOnly? IdIssueDate { get; set; }

    public string? IdIssuePlace { get; set; }

    public string? TaxIdentificationNumber { get; set; }

    public string? ProvinceCodeIssue { get; set; }

    public string? OldUsercode { get; set; }

    public string? DecisionNo { get; set; }

    public DateOnly? SeniorityCompany { get; set; }

    public DateOnly? SeniorityWork { get; set; }

    public DateOnly? StartSuspendAt { get; set; }

    public DateOnly? EndSuspendAt { get; set; }

    public string? JobDescription { get; set; }

    public DateOnly? JoinDate { get; set; }

    public DateOnly? InsuranceJoinDate { get; set; }

    public string? InsuranceCode { get; set; }

    public string? InsuranceId { get; set; }

    public string? InsuranceIdnumber { get; set; }

    public DateOnly? InsuranceStartMonth { get; set; }

    public string? InsuranceNo { get; set; }

    public DateOnly? InsuranceEndAt { get; set; }

    public string? TimeNotUseForInsurance { get; set; }

    public DateOnly? ProbationStart { get; set; }

    public DateOnly? ProbationEnd { get; set; }

    public DateOnly? TerminateDate { get; set; }

    public int? Dathanhtoanluong { get; set; }

    public string? ReasonTerminate { get; set; }

    public string? BirthPlace { get; set; }

    public int? BirthPlaceProvince { get; set; }

    public int? BirthPlaceDistrict { get; set; }

    public int? BirthPlaceWard { get; set; }

    public int? HometownProvince { get; set; }

    public int? HometownDistrict { get; set; }

    public int? HometownWard { get; set; }

    public int? HomeAddressProvince { get; set; }

    public string? HomeAddressWard { get; set; }

    public int? HomeAddressDistrict { get; set; }

    public string? HomeAddress { get; set; }

    public int? TempAddressProvince { get; set; }

    public int? TempAddressDistrict { get; set; }

    public int? TempAddressWard { get; set; }

    public string? TempAddress { get; set; }

    public string? HealthCareNo { get; set; }

    public string? Email { get; set; }

    public string? PrivateEmail { get; set; }

    public string? Phone { get; set; }

    public string? Mobilephone { get; set; }

    public short? NationId { get; set; }

    public string FileCode { get; set; } = null!;

    public short? ReligionId { get; set; }

    public short? MarriedId { get; set; }

    public string? Language { get; set; }

    public string? Computer { get; set; }

    public short? Citizen { get; set; }

    public short? Isforeign { get; set; }

    public string? ProvinceIdentificationCode { get; set; }

    public short? EthnicityId { get; set; }

    public string? PassportNo { get; set; }

    public DateOnly? PassportIssueDate { get; set; }

    public DateOnly? PassportExpriedDate { get; set; }

    public string? PassportIssuePlace { get; set; }

    public string? Taxcode { get; set; }

    public DateOnly? DateOfTaxIssue { get; set; }

    public string? BankAccountNumber { get; set; }

    public string? BankAccountType { get; set; }

    public string? Bank { get; set; }

    public string? BankBranch { get; set; }

    public string? BankAddress { get; set; }

    public string? AtmAccountNumber { get; set; }

    public DateOnly? DateUpdateAtmAccount { get; set; }

    public string? Notes { get; set; }

    public string? Password { get; set; }

    public string? AccessMenu { get; set; }

    public int IsDirector { get; set; }

    public short IsAdmin { get; set; }

    public string? LicenseKey { get; set; }

    public string? Token { get; set; }

    public short Status { get; set; }

    public DateTime LastLogon { get; set; }

    public string? IpLastLogin { get; set; }

    public DateTime Modified { get; set; }

    public DateTime Created { get; set; }

    public short? EmployeeStatusId { get; set; }

    public int? Groupactionid { get; set; }

    public int? GroupAccessId { get; set; }

    public int? RoleId { get; set; }

    public string? Homephone { get; set; }

    public string? Comment { get; set; }

    public DateOnly? JoinUnionAt { get; set; }

    public string? UnionId { get; set; }

    public DateOnly? JoinLaborUnionAt { get; set; }

    public string? LaborUnionId { get; set; }

    public DateOnly? JoinPrePartyAt { get; set; }

    public DateOnly? JoinPartyAt { get; set; }

    public string? PartyId { get; set; }

    public short PartyPayMethod { get; set; }

    public DateOnly? JoinArmyAt { get; set; }

    public DateOnly? LeaveArmyAt { get; set; }

    public short? ElderlyLabor { get; set; }

    public int? PartyCellId { get; set; }

    public DateOnly? RetirementDate { get; set; }

    public DateOnly? ReservationStartAt { get; set; }

    public DateOnly? ReservationEndAt { get; set; }

    public string? SafetySanitationDepartment { get; set; }

    public string? FireDepartment { get; set; }

    public int? PositionSubJobId { get; set; }

    public double? SalarySubJob { get; set; }

    public string? Bonus { get; set; }

    public string? Discipline { get; set; }

    public string? CareerCode { get; set; }

    public int? CareerId { get; set; }

    public string? HostNumber { get; set; }

    public string? Mahogiadinh { get; set; }

    public string? HostFullname { get; set; }

    public DateOnly? HostBirthday { get; set; }

    public decimal? HostYearOfBirth { get; set; }

    public string? HostIdNumber { get; set; }

    public int? HostRelationId { get; set; }

    public string? HostPhone { get; set; }

    public int HostSex { get; set; }

    public string? ConditionWork { get; set; }

    public DateOnly? Stopwdate { get; set; }

    public DateOnly? Regwdate { get; set; }

    public string? AdministrativeCouncil { get; set; }

    public int Direct { get; set; }

    public int? JobId { get; set; }

    public string? JobCode { get; set; }

    public string? UniformShirtSize { get; set; }

    public string? UniformTrousersSize { get; set; }

    public int? CountryId { get; set; }

    public short? SalaryType { get; set; }

    public DateOnly? BackWork { get; set; }

    public int? SchoolId { get; set; }

    public int? QualificationId { get; set; }

    public int? MajorId { get; set; }

    public int? EducationId { get; set; }

    public DateOnly? OldLaborAt { get; set; }

    public string NumberOfFired { get; set; } = null!;

    public short Tinhluongnhuphongban { get; set; }

    public short? Bietmay { get; set; }

    public string? KindOfHealth { get; set; }

    public string? NoteForKindOfHealth { get; set; }

    public string? Experience { get; set; }

    public string? Ndtt { get; set; }

    public short IsManageAll { get; set; }

    public DateTime CreatedAt { get; set; }
}
