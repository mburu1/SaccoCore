using System.Text.Json.Serialization;
using Asp.Versioning;
using Hangfire;
using Hangfire.Dashboard;
using SaccoCore.Api.Middleware;
using SaccoCore.Application;
using SaccoCore.Infrastructure;
using SaccoCore.Infrastructure.BackgroundJobs;
using Serilog;

const string FrontendsCorsPolicy = "SaccoCoreFrontends";

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Enums (e.g. PaymentChannel) serialize as their readable names, not raw integers - matters for
// request/response bodies since MemberDto.Status is already a string via AutoMapper and clients
// shouldn't have to guess what 2 means.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
}).AddMvc().AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// The Angular ops portal and React reporting dashboard are separate origins in dev (and likely in
// prod too, unless fronted by the same reverse proxy), so the Api must opt them into CORS explicitly.
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendsCorsPolicy, policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseCors(FrontendsCorsPolicy);
app.UseAuthorization();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new AllowAllHangfireDashboardAuthFilter()]
});

HangfireJobScheduler.ScheduleRecurringJobs();

app.MapControllers();

app.Run();

// Dev-only: replace with a real auth filter (e.g. require an admin role) before deploying.
file class AllowAllHangfireDashboardAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}

// Top-level statements generate an internal Program class; this partial declaration widens it to
// public so WebApplicationFactory<Program> can be used from the SaccoCore.Api.Tests assembly.
public partial class Program { }
