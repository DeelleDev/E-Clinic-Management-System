using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Patient
{
	public int PatientId { get; set; }

	public string? FirstName { get; set; }

	public string? LastName { get; set; }

	public string? MiddleName { get; set; }

	public DateOnly? DateOfBirth { get; set; }

	public string? Address { get; set; }

	public string? Phone { get; set; }

	public string? Email { get; set; }

	public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

	public virtual ICollection<MedicalCard> MedicalCards { get; set; } = new List<MedicalCard>();

	public string FullName => $"{LastName} {FirstName} {MiddleName}";
}
