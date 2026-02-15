using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.DBModels;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? Role { get; set; }

    public int? EmployeeSpecialtyId { get; set; }

    public string? Department { get; set; }

    public string? Password { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public decimal? Salary { get; set; }

    public bool? Active { get; set; }

	public bool? MustChangePassword { get; set; }

	public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<FinancialAccounting> FinancialAccountings { get; set; } = new List<FinancialAccounting>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    public virtual Specialty? EmployeeSpecialty { get; set; }

    public virtual ICollection<UserActionLog> UserActionLogs { get; set; } = new List<UserActionLog>();

	[NotMapped]
	public string FullName => $"{LastName} {FirstName} {MiddleName}";

	[NotMapped]
	public string ShortNameAndSpecialty => $"{LastName} {FirstName.First()}. {MiddleName.First()}. {(EmployeeSpecialty != null ? EmployeeSpecialty.Name : ' ')}";
}
