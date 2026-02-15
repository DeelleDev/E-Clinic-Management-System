using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.DBModels;

public partial class Appointment
{
	public int AppointmentId { get; set; }

	public int? AppointmentMedicalCardId { get; set; }

	public int? AppointmentPatientId { get; set; }

	public int? AppointmentEmployeeId { get; set; }

	public DateOnly? Date { get; set; }

	public TimeOnly? StartTime { get; set; }

	public TimeOnly? EndTime { get; set; }

	public string? ClinicalDiagnosis { get; set; }

	public string? Comment { get; set; }

	public decimal? TotalAmountPaid { get; set; }

	public string? Status { get; set; }

	public virtual ICollection<AppointmentDiagnosis> AppointmentDiagnoses { get; set; } = new List<AppointmentDiagnosis>();

	public virtual ICollection<AppointmentExamination> AppointmentExaminations { get; set; } = new List<AppointmentExamination>();

	public virtual ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();

	public virtual Employee? AppointmentEmployee { get; set; }

	public virtual MedicalCard? AppointmentMedicalCard { get; set; }

	public virtual Patient? AppointmentPatient { get; set; }

	public virtual ICollection<PrescribedMedication> PrescribedMedications { get; set; } = new List<PrescribedMedication>();

	[NotMapped]
	public List<Diagnosis>? DiagnosisList => AppointmentDiagnoses.Select(ss => ss.DiagnosisAppointment).ToList();
	[NotMapped]
	public List<Examination>? ExaminationsList => AppointmentExaminations.Select(ss => ss.ExaminationAppointment).ToList();
	[NotMapped]
	public List<Service>? ServicesList => AppointmentServices.Select(ss => ss.ServiceAppointment).ToList();
	[NotMapped]
	public string? Services => string.Join("; ", AppointmentServices.Select(ss => ss.ServiceAppointment.Name).ToList());
}
