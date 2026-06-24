namespace CampusRouteLab.Services;

public interface IAppInfoService
{
	DateTime GetLaunchTime { get; }
	Guid GetIdentificator { get; }
}
