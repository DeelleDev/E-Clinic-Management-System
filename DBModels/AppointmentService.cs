using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class AppointmentService
{
	public int RecordId { get; set; }

	public int? AppointmentServiceId { get; set; }

	public int? ServiceAppointmentId { get; set; }

	public virtual Appointment? AppointmentServiceNavigation { get; set; }

	public virtual Service? ServiceAppointment { get; set; }
}

