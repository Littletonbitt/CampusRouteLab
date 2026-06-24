using CampusRouteLab.Models;

namespace CampusRouteLab.Services;

public class DiagnosticsReportService
{
	private readonly IAppInfoService _appInfo;
	private readonly IRequestContextService _requestService;
	private readonly ITransientMarkerService _markerService;
	private readonly IStudentCatalogService _catalogService;

	public DiagnosticsReportService(
				IAppInfoService appInfo, 
				IRequestContextService requestService, 
				ITransientMarkerService markerService,
				IStudentCatalogService catalogService
				)
	{
		_appInfo = appInfo;
		_requestService = requestService;
		_markerService = markerService;
		_catalogService = catalogService;
	}

	public object GetServices()
	{
		var groups = _catalogService.GetAllStudentsWithGroups();

		var groupSummaries = groups.Select(g => 
				new 
				{
					groupName = g.Key,
					studentsCount = g.Value.Count,
					students = g.Value.Select(gs => 
							new { gs.Name, gs.Id})
				}
		);
		return new 
		{
			AppInfo = new 
			{
				_appInfo.GetLaunchTime,
				_appInfo.GetIdentificator
			},

			RequestService = new 
			{
				_requestService.GetRequestTime,
				_requestService.GetRequestId
			},

			MarkerService = new
			{
				_markerService.GetMarkerId
			},

			StudentCatalog = new 
			{
				groups = groupSummaries,
				groupsCount = groups.Count,
				studentsCount = groups.Sum(list => list.Value.Count)
			}
		};
	}

}
