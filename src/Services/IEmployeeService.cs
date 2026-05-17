using BirthdayWisher.Models;

namespace BirthdayWisher.Services;

public interface IEmployeeService
{
    List<Employee> GetAllEmployees();
    List<Employee> GetTodaysBirthdays();

    // Returns everyone on the same team, excluding the birthday person
    List<Employee> GetTeammates(Employee employee);
}
