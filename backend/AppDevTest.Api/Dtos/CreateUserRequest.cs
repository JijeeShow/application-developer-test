using System.ComponentModel.DataAnnotations;

namespace AppDevTest.Api.Dtos;

// body of POST /api/users
public class CreateUserRequest
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = "";

    [Required, MaxLength(100)]
    public string LastName { get; set; } = "";

    [Required, EmailAddress, MaxLength(255)]
    public string Email { get; set; } = "";

    [Required, RegularExpression(@"^0\d{8,9}$", ErrorMessage = "Phone must start with 0 and be 9-10 digits")]
    public string Phone { get; set; } = "";

    public string? Profile { get; set; }

    [Required]
    public DateOnly? Birthday { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? OccupationId { get; set; }
}
