using CampusRouteLab.Models;

namespace CampusRouteLab.Services;

public class StudentCatalogService: IStudentCatalogService
{
	private readonly Dictionary<string, List<Student>> _groups;

	public StudentCatalogService()
	{
		_groups = new Dictionary<string, List<Student>>
		{
			["CS-101"] = new() { new Student("Alice", 1), new Student("Bob", 2) },

			["CS-102"] = new() { new Student("Alice2", 3), new Student("Bob2", 4) }
		};
	}
	public Dictionary<string, List<Student>> GetAllStudentsWithGroups() => _groups;

	public List<Student>? StudentsByGroup(string groupName) => 
		_groups.TryGetValue(groupName, out var studentGroup) ? studentGroup : null;

	public Student? GetStudentData(string name, int id) => 
		StudentsByGroup(name)?.FirstOrDefault(s => s.Id == id);

	public DateTime GetCreationTime { get; } = DateTime.UtcNow;
}   
