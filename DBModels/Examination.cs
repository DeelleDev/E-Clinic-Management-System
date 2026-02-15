using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Examination
{
	public int ExaminationId { get; set; }

	public string? Name { get; set; }

	public string? Category { get; set; }

	public virtual ICollection<AppointmentExamination> AppointmentExaminations { get; set; } = new List<AppointmentExamination>();
}
