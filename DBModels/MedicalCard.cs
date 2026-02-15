using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class MedicalCard
{
	public int MedicalCardId { get; set; }

	public int? MedicalCardPatientId { get; set; }

	public DateOnly? CreationDate { get; set; }

	public string? Allergies { get; set; }

	public string? ChronicIllnesses { get; set; }

	public string? Notes { get; set; }

	public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

	public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

	public virtual Patient? MedicalCardPatient { get; set; }
}
