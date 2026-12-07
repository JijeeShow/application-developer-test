using System;
using System.Collections.Generic;

namespace AppDevTest.Api.Models;

public partial class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Profile { get; set; }

    public DateOnly Birthday { get; set; }

    public int OccupationId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual MasterOccupation Occupation { get; set; } = null!;
}
