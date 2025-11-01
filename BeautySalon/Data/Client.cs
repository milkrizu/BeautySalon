using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class Client
{
    public int ClientId { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? BonusPoints { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
