using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Document
{
	public int DocumentId { get; set; }

	public int? DocumentMedicalCardId { get; set; }

	public string? DocumentName { get; set; }

	public string? Description { get; set; }

	public DateOnly? Date { get; set; }

	public string? FileName { get; set; }

	public byte[]? FileData { get; set; }

	public virtual MedicalCard? DocumentMedicalCard { get; set; }
}
