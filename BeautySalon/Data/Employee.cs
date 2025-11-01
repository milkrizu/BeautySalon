using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public string RoleName { get; set; } = null!;

    public DateOnly? HireDate { get; set; }

    public decimal? Salary { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<MasterSchedule> MasterSchedules { get; set; } = new List<MasterSchedule>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
