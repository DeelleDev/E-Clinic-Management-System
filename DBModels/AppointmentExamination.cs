using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class AppointmentExamination
{
	public int RecordId { get; set; }

	public int? AppointmentExaminationId { get; set; }

	public int? ExaminationAppointmentId { get; set; }

	public virtual Appointment? AppointmentExaminationNavigation { get; set; }

	public virtual Examination? ExaminationAppointment { get; set; }
}
