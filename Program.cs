using CampusRouteLab.Middleware;
using CampusRouteLab.Services;
using Microsoft.Extensions.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRouting();
builder.Services.AddCampusServices();

var app = builder.Build();

app.UseRequestAudit();
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(options => 
{
	options.SwaggerEndpoint("/openapi/v1.json", "CampusRouteLab_v1.0.0");		
});

app.Use(async (context, next) => { 
	try
	{
		await next();
	}
	catch (BadHttpRequestException ex) when (ex.Message.Contains("parameter") || ex.Message.Contains("route"))
	{
		context.Response.StatusCode = 400;
		context.Response.ContentType = "application/json";
		await context.Response.WriteAsJsonAsync(new
		{
			error = "missig required route parameter",
			detail = ex.Message,
			hint = "Check that the URL uncludes all required segments, e.g., /students/CS-101"
		});
	}
	catch (Exception ex)
	{
		context.Response.StatusCode = 500;
		context.Response.ContentType = "application/json";
		await context.Response.WriteAsJsonAsync( new { error = "Internal server error", detail = ex.Message });
	}
});

app.MapGet("/", async (HttpContext context) => 
{
	context.Response.ContentType = "text/html";
	await context.Response.WriteAsync(@"
			<h1>CampusRouteLab Diagnostic Service</h1>
			<ul>
				<li><a href=""/"">/</a>: Starting page</li>
			    	<li><a href=""/students"">/students</a>: A list of available studying groups and a students count in each group</li>
			    	<li><a href=""/students/{group}"">/students/{group}</a>: A list of students who belongs to a specified group</li>
			    	<li><a href=""/students/{group}/{id}"">/students/{group}/{id}</a>: 
					Returns a student by his id and group name. If a student isn't found - 404.
				</li>
			    	<li><a href=""/reports/{section?}"">/reports/{section?}</a>: 
					A route with an optional parameter, use value = overview
				</li>
			    	<li><a href=""/portal/{module=home}/{page=index}/{id?}"">/portal/{module=home}/{page=index}/{id?}</a>: 
					A route with default values.
				</li>
			    	<li><a href=""/files/{**path}"">/files/{**path}</a>: Catch-all route: returns the whole path after /files/</li>
			    	<li><a href=""/routes"">/routes</a>: 
					All registered Endpoints via EndpointDataSource
				</li>
    				<li><a href=""/diag/lifetimes"">/diag/lifetimes</a>: 
					Show time tags for a singleton, a scoped and a transient in a one query
				</li>
    				<li><a href=""/diag/lifetimes/check"">/diag/lifetimes/check</a>: 
					Resolve the same service twice and compare them
				</li>
    				<li><a href=""/diag/request-services"">/diag/request-services</a>: 
					Get a dependency via HttpContext.RequestServices.GetRequiredService
				</li>
    				<li><a href=""/diag/app-services"">/diag/app-services</a>: Get a singleton service via app.Services.GetRequiredService</li>
			</ul>
			");
});

app.MapGet("/students", GetStudentsHandler);

app.MapGet("/students/{group}", async (string group, IStudentCatalogService catalog) => 
{
	var students = catalog.StudentsByGroup(group);
	return students is null
		? Results.NotFound($"Group {group} not found")
		: Results.Json( new { group, students });
});

app.MapGet("/students/{group}/{id}", async (string group, int id, IStudentCatalogService catalog) => 
{
	var student = catalog.GetStudentData(group, id);
	return student is null
        	? Results.NotFound($"Student with id {id} in group '{group}' not found")
        	: Results.Json(new { group, student });
});

app.MapGet("/reports/{section?}", (string? section) => 
{
	section = string.IsNullOrEmpty(section) ? "overview" : section;
	return Results.Ok($"Report section: {section}");
});

app.MapGet("/portal/{module=home}/{page=index}/{id?}", (string module, string page, int? id) => 
{
	return Results.Ok($"module: {module}, page: {page}, id: {id}");
});

app.MapGet("/files/{**path}", (string? path) => 
{
	return Results.Ok($"The whole path after /files/ is: {path}");
		
})
.WithName("/files/{**path}")
.WithDescription("Showing catch-all parameter");


app.MapGet("/diag/lifetimes", (
			IStudentCatalogService studentService,
			IAppInfoService appService,
			IRequestContextService requestService,
			ITransientMarkerService markerService,
			DiagnosticsReportService reportService
			) => 
{
	var direct = new 
	{
		Singleton = new { studentTime = studentService.GetCreationTime, appTime = appService.GetLaunchTime },
		Scoped = new { requestTime = requestService.GetRequestTime },
		Transient = new { markerTime = markerService.GetInstanceTime }
	};

	var fromReport = reportService.GetServices();

	return Results.Json( new { direct, viaReport = fromReport });
});

app.MapGet("/diag/lifetimes/check", (IServiceProvider serviceProvider) => 
{
	var app1 = serviceProvider.GetRequiredService<IAppInfoService>();
	var app2 = serviceProvider.GetRequiredService<IAppInfoService>();

	var request1 = serviceProvider.GetRequiredService<IRequestContextService>();
	var request2 = serviceProvider.GetRequiredService<IRequestContextService>();

	var marker1 = serviceProvider.GetRequiredService<ITransientMarkerService>();
	var marker2 = serviceProvider.GetRequiredService<ITransientMarkerService>();

	bool AppIsEqual = app1.GetLaunchTime == app2.GetLaunchTime;
	bool RequestIsEqual = request1.GetRequestTime == request2.GetRequestTime;
	bool MarkerIsEqual = marker1.GetInstanceTime == marker2.GetInstanceTime;

	return Results.Json( new 
			{
				App = new 
				{
					FirstAppTime = app1.GetLaunchTime,
					SecondAppTime = app2.GetLaunchTime,
					AppIsEqual = AppIsEqual
				},
				Request = new 
				{
					FirstRequestTime = request1.GetRequestTime,
					SecondRequestTime = request2.GetRequestTime,
					RequestIsEqual = RequestIsEqual
				},
				Marker = new
				{
					FirstMarkerTime = marker1.GetInstanceTime,
					SecondMarkerTime = marker2.GetInstanceTime,
					MarkerIsEqual = MarkerIsEqual
				}
			});
});

app.MapGet("/diag/request-services", (HttpContext context) => 
{
	var studentService = context.RequestServices.GetRequiredService<IStudentCatalogService>();
        var appService = context.RequestServices.GetRequiredService<IAppInfoService>();
        var requestService = context.RequestServices.GetRequiredService<IRequestContextService>();
        var markerService = context.RequestServices.GetRequiredService<ITransientMarkerService>();
        var reportService = context.RequestServices.GetRequiredService<DiagnosticsReportService>();

	return Results.Json( new 
			{
				studentService = new { studentService.GetCreationTime }, 
				appService = new { appService.GetLaunchTime, appService.GetIdentificator },
				requestService = new { requestService.GetRequestTime, requestService.GetRequestId }, 
				markerService = new { markerService.GetInstanceTime, markerService.GetMarkerId },
				reportService = reportService.GetServices()
			});
});

app.MapGet("/diag/app-services", () => 
{
	var appService = app.Services.GetRequiredService<IAppInfoService>();
	return Results.Json( new { appService.GetLaunchTime, appService.GetIdentificator });
});


app.MapGet("/routes", (IEnumerable<EndpointDataSource> dataServices) => 
{
	var allEndpoints = dataServices.SelectMany(ds => ds.Endpoints);
	return Results.Text(string.Join("\n", allEndpoints));
});

static IResult GetStudentsHandler(IStudentCatalogService catalog)
{
    var groups = catalog.GetAllStudentsWithGroups();
    var result = groups.Select(g => new { Group = g.Key, StudentCount = g.Value.Count });
    return Results.Json(result);
}

app.Run();
