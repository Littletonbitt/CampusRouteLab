namespace CampusRouteLab.Services;

public class TransientMarkerService: ITransientMarkerService
{
	public Guid GetMarkerId { get; } = Guid.NewGuid();
	public DateTime GetInstanceTime { get; } = DateTime.UtcNow;
} 
