using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Time
{
	public int TimeId { get; set; }

	public int? TimeScheduleId { get; set; }

	public int? Weekday { get; set; }

	public TimeOnly? StartTime { get; set; }

	public TimeOnly? EndTime { get; set; }

	public TimeOnly? AppointmentTime { get; set; }

	public string? Status { get; set; }

	public virtual Schedule? TimeSchedule { get; set; }

	public string WorkHours => $"{StartTime}-{EndTime}";

}
