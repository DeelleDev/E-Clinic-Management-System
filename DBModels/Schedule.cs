using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Schedule
{
	public int ScheduleId { get; set; }

	public int? ScheduleEmployeeId { get; set; }

	public DateOnly? CreationDate { get; set; }

	public int? WeekNumber { get; set; }

	public virtual Employee? ScheduleEmployee { get; set; }

	public virtual ICollection<Time> Times { get; set; } = new List<Time>();

	public TimeSpan? TotalWorkTime
    {
        get
        {
            TimeSpan? totalWorkTime = TimeSpan.Zero;

            foreach (Time time in Times)
            {
                totalWorkTime += time.EndTime - time.StartTime;
            }
            return totalWorkTime;
        }
    }

    public string? TotalWorkTimeString
    {
        get
        {
            TimeSpan? totalWorkTime = TimeSpan.Zero;

            foreach (Time time in Times)
            {
                totalWorkTime += time.EndTime - time.StartTime;
            }
            return "Cумарний час:" + totalWorkTime.Value.Hours.ToString("00") + ":" + totalWorkTime.Value.Minutes.ToString("00");
        }
    }

    public Dictionary<int, List<Time>> ScheduleByDay
    {
        get
        {
            var scheduleByDay = new Dictionary<int, List<Time>>();

            for (int i = 1; i < 8; i++)
            {
                var daySchedule = Times.Where(t => t.Weekday == i).ToList();
                scheduleByDay.Add(i - 1, daySchedule);
            }

            return scheduleByDay;
        }
    }
}
