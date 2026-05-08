namespace CampusRouteLab.Services;
using CampusRouteLab.Models;

public class StudentCatalogService : IStudentCatalogService
{
    private readonly Dictionary<string, List<Student>> _catalog;

    public StudentCatalogService()
    {
        _catalog = new Dictionary<string, List<Student>>
        {
            ["CS-101"] = new() { new("1", "Alice", "CS-101"), new("2", "Bob", "CS-101") },
            ["MATH-202"] = new() { new("10", "Charlie", "MATH-202"), new("11", "Diana", "MATH-202") }
        };
    }

    public IEnumerable<string> GetGroupNames() => _catalog.Keys;
    public IEnumerable<Student> GetStudentsByGroup(string group) => _catalog.GetValueOrDefault(group, new());
    public Student? GetStudentById(string group, string id) => _catalog.GetValueOrDefault(group)?.FirstOrDefault(s => s.Id == id);
}