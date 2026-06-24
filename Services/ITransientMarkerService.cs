namespace CampusRouteLab.Services;

public interface ITransientMarkerService
{
	Guid GetMarkerId { get; }
	DateTime GetInstanceTime { get; }
}
