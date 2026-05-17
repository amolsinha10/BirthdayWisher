namespace BirthdayWisher.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Department { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    // Compares only Month+Day so the check works regardless of birth year
    public bool HasBirthdayToday =>
        DateOfBirth.Month == DateOnly.FromDateTime(DateTime.Today).Month &&
        DateOfBirth.Day   == DateOnly.FromDateTime(DateTime.Today).Day;
}
