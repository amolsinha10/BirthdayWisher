using System.Text.Json;
using System.Text.Json.Serialization;
using BirthdayWisher.Models;

namespace BirthdayWisher.Services;

// System.Text.Json has no built-in DateOnly converter in .NET 8 when reading from JSON strings
public class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    private const string Format = "yyyy-MM-dd";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => DateOnly.ParseExact(reader.GetString()!, Format, null);

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(Format));
}

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees;

    public EmployeeService(string jsonFilePath)
    {
        if (!File.Exists(jsonFilePath))
            throw new FileNotFoundException($"employees.json not found at: {jsonFilePath}");

        var options = new JsonSerializerOptions
        {
            // Allow "name" in JSON to match "Name" in C# class
            PropertyNameCaseInsensitive = true,
            Converters = { new DateOnlyJsonConverter() }
        };

        var json = File.ReadAllText(jsonFilePath);
        _employees = JsonSerializer.Deserialize<List<Employee>>(json, options)
                     ?? throw new InvalidOperationException("employees.json is empty or invalid.");
    }

    public List<Employee> GetAllEmployees() => _employees;

    public List<Employee> GetTodaysBirthdays()
        => _employees.Where(e => e.HasBirthdayToday).ToList();

    // Everyone on the same team except the birthday person themselves
    public List<Employee> GetTeammates(Employee employee)
        => _employees
            .Where(e => e.TeamName == employee.TeamName && e.Id != employee.Id)
            .ToList();
}
