using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class SpecialtyService
{
	public int RecordId { get; set; }

	public int? SpecialtyServiceId { get; set; }

	public int? ServiceSpecialtyId { get; set; }

	public virtual Service? ServiceSpecialty { get; set; }

	public virtual Specialty? SpecialtyServiceNavigation { get; set; }
}
