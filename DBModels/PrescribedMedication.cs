using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class PrescribedMedication
{
	public int PrescriptionId { get; set; }

	public int? PrescribedAppointmentId { get; set; }

	public string? MedicationName { get; set; }

	public string? Duration { get; set; }

	public string? Comment { get; set; }

	public virtual Appointment? PrescribedAppointment { get; set; }
}
