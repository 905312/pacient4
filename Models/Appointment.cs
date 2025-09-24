using System;
using System.Collections.Generic;

namespace pacient4.Models;

public partial class Appointment
{
    public int Appointmentid { get; set; }

    public int Patientid { get; set; }

    public int Specialistid { get; set; }

    public DateTime Appointmentdate { get; set; }

    public string? Status { get; set; }

    public virtual Patient Patient { get; set; } = null!;

    public virtual Specialist Specialist { get; set; } = null!;
}
