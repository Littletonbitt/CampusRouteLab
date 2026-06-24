namespace CampusRouteLab.Services;

public interface IRequestContextService
{
	DateTime GetRequestTime { get; }
	Guid GetRequestId { get; }
}
