namespace CampusRouteLab.Models;

public class Student
{
	public string Name { get; set ; }
	public int Id { get; set; }

	public Student(string name, int id) 
	{
		this.Name = name;
		this.Id = id;
	}
}
