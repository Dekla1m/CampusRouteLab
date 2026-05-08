namespace CampusRouteLab.Services;
using CampusRouteLab.Models;

public interface IStudentCatalogService
{
    IEnumerable<string> GetGroupNames();
    IEnumerable<Student> GetStudentsByGroup(string group);
    Student? GetStudentById(string group, string id);
}