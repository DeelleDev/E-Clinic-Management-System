using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.DBModels;

public partial class Specialty
{
	public int SpecialtyId { get; set; }

	public string? Name { get; set; }

	public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

	public virtual ICollection<SpecialtyService> SpecialtyServices { get; set; } = new List<SpecialtyService>();
	
	[NotMapped]
	public string? Services => string.Join("; ", SpecialtyServices.Select(ss => ss.ServiceSpecialty.Name).ToList());
	
	[NotMapped]
	public List<string>? ServicesList => SpecialtyServices.Select(ss => ss.ServiceSpecialty.Name).ToList();
}
