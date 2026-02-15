using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.DBModels;

public partial class UserActionLog
{
	public int LogId { get; set; }

	public int? UserId { get; set; }

	public string? ActionType { get; set; }

	public string? Description { get; set; }

	public DateTime? ActionDateTime { get; set; }

	public virtual Employee? User { get; set; }

	[NotMapped]
	public string formattedDateTime => ActionDateTime.Value.ToString("yyyy-MM-dd HH:mm:ss");

}
