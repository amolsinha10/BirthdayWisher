using BirthdayWisher.Models;

namespace BirthdayWisher.Services;

public interface IEmailService
{
    Task SendBirthdayEmailAsync(Employee birthdayPerson, List<Employee> teammates);
}
