namespace Restaurant.Application.DTOs.Account;

public sealed class UpdateEmployeeProfileRequest
{
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateOnly? BirthDate { get; set; }
}
