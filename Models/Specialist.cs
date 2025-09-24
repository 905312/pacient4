using System;
using System.Collections.Generic;

namespace pacient4.Models;

public partial class Specialist
{
    public int Specialistid { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Specialty { get; set; } = null!;

    public string? Officenumber { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
