using CampusRouteLab.Models;

namespace CampusRouteLab.Services;

public interface IStudentCatalogService
{
	public Student? GetStudentData(string name, int id);
	public DateTime GetCreationTime { get; }
	public Dictionary<string, List<Student>> GetAllStudentsWithGroups();
	public List<Student>? StudentsByGroup(string groupName);
}
