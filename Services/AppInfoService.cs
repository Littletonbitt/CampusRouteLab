using System.Diagnostics;

namespace CampusRouteLab.Services;

public class AppInfoService: IAppInfoService
{
	public DateTime GetLaunchTime { get; } = Process.GetCurrentProcess().StartTime;
	public Guid GetIdentificator { get; } = Guid.NewGuid();
}
