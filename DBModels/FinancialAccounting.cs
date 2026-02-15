using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class FinancialAccounting
{
	public int TransactionId { get; set; }

	public int? ManagerId { get; set; }

	public DateOnly? TransactionDate { get; set; }

	public string? TransactionType { get; set; }

	public string? TransactionDescription { get; set; }

	public decimal? Amount { get; set; }

	public virtual Employee? Manager { get; set; }
}
