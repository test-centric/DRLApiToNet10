using DRLService.Api.Endpoints;
using DRLService.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 2_147_483_648;
});

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().WithMethods("GET", "POST").AllowAnyHeader()));
builder.Services.Configure<LegacyWcfOptions>(builder.Configuration.GetSection("LegacyWcf"));
builder.Services
    .AddHttpClient<ILegacyWcfGateway, LegacyWcfGateway>(client =>
    {
        client.Timeout = TimeSpan.FromHours(10) + TimeSpan.FromMinutes(10);
    })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    });

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/swagger", options => options
        .WithTitle("DRL Service API (Development)")
        .DisableAgent());
}

app.MapGet("/health", () => TypedResults.Ok(
        "API host is running; downstream operation availability is not checked."))
    .WithName("GetApiHostHealth")
    .WithSummary("Check that the API host is running")
    .WithDescription("Liveness only; this does not assert that downstream dependencies are reachable.")
    .Produces<string>(StatusCodes.Status200OK);

app.MapLegacyWcfEndpoints();

app.Run();
