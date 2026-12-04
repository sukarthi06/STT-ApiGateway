using Gateway.Api.Extensions;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddGatewayKeyVault();
builder.AddServiceDefaults();

builder.Host.AddHostInfrastructure(builder.Configuration);
if (!builder.Environment.IsEnvironment("Local"))
{
    builder.Services.AddObservability(builder.Configuration);
}

builder.Services.AddGatewayAuth(builder.Configuration); 
builder.Services.AddGatewayProxy(builder.Configuration);
builder.Services.AddGatewayCors(builder.Configuration);
builder.Services.AddGatewayRateLimiting(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseNoStoreForApi();

app.UseCors(CorsExtensions.PolicyName);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
{
    app.MapScalarApiReference(options =>
    {
        options.AddDocument("auth", "Auth Service", "/docs/auth/openapi/v1.json");
        options.AddDocument("recordings", "Recording Service", "/docs/recordings/openapi/v1.json");
        options.AddDocument("clinical", "Clinical Service", "/docs/clinical/openapi/v1.json");
        options.AddDocument("voicecapture", "Voice Capture Service", "/docs/voicecapture/openapi/v1.json");
        options.AddDocument("composition", "Composition Service", "/docs/composition/openapi/v1.json");

        options.Servers = [new ScalarServer("/")];   // Try-it goes via the gateway
    }).AllowAnonymous();
}

app.MapGet("/health", () => Results.Ok()).AllowAnonymous();

app.MapReverseProxy();

app.Run();