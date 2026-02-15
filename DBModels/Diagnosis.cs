using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Diagnosis
{
	public int DiagnosisId { get; set; }

	public string? DiagnosisName { get; set; }

	public string? Code { get; set; }

	public virtual ICollection<AppointmentDiagnosis> AppointmentDiagnoses { get; set; } = new List<AppointmentDiagnosis>();
}
