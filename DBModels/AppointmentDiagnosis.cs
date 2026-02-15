using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class AppointmentDiagnosis
{
	public int RecordId { get; set; }

	public int? AppointmentDiagnosisId { get; set; }

	public int? DiagnosisAppointmentId { get; set; }

	public virtual Appointment? AppointmentDiagnosisNavigation { get; set; }

	public virtual Diagnosis? DiagnosisAppointment { get; set; }
}

