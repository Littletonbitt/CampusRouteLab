namespace CampusRouteLab.Services;

public class RequestContextService: IRequestContextService
{
	public DateTime GetRequestTime { get; } = DateTime.UtcNow;
	public Guid GetRequestId { get; } = Guid.NewGuid();
}
