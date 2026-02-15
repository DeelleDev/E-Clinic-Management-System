using System;
using System.Collections.Generic;

namespace Clinic.DBModels;

public partial class Medication
{
    public int MedicationId { get; set; }

    public string? Name { get; set; }
}
