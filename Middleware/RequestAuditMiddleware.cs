using CampusRouteLab.Services;

namespace CampusRouteLab.Middleware;

public class RequestAuditMiddleware
{
	private readonly RequestDelegate _next;
	private readonly IAppInfoService _appInfo;
	
	public RequestAuditMiddleware(RequestDelegate next, IAppInfoService appInfo)
	{
		_next = next;
		_appInfo = appInfo;
	}	

	public async Task InvokeAsync(HttpContext context, IRequestContextService requestContext, ITransientMarkerService markerService)
	{
		var start = DateTime.UtcNow;
		Console.WriteLine($"[TIME]: {start} - The request is processing");
		context.Response.OnStarting(() => 
		{
			context.Response.Headers.Append("X-App-Instance", _appInfo.GetIdentificator.ToString());
			context.Response.Headers.Append("X-Request-Id", requestContext.GetRequestId.ToString());
			context.Response.Headers.Append("X-Transient-Id", markerService.GetMarkerId.ToString());
			return Task.CompletedTask;
		});

		await _next(context);

		if (context.Request.Path.StartsWithSegments("/diag"))
		{
			Console.WriteLine($"[DIAG] {context.Request.Path} - " +
                              		$"Transient: {markerService.GetMarkerId}, " +
                              		$"Scoped: {requestContext.GetRequestId}, " +
                              		$"Duration: {(DateTime.UtcNow - start).TotalMilliseconds}ms");
		} 
	}
}
