using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Service
{
	public int ServiceId { get; set; }

	public string? Name { get; set; }

	public string? Description { get; set; }

	public string? Category { get; set; }

	public decimal? Cost { get; set; }

	public virtual ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();

	public virtual ICollection<SpecialtyService> SpecialtyServices { get; set; } = new List<SpecialtyService>();

	public string? Specialties => string.Join("; ", SpecialtyServices.Where(ss => ss.ServiceSpecialtyId == ServiceId).Select(ss => ss.SpecialtyServiceNavigation.Name).ToList());
    public List<string>? SpecialtiesList => SpecialtyServices.Where(ss => ss.ServiceSpecialtyId == ServiceId).Select(ss => ss.SpecialtyServiceNavigation.Name).ToList();
}
