using System.Text.Json.Serialization;
using Catalog.Infrastructure;
using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<HostOptions>(options =>
{
    var seconds = builder.Configuration.GetValue("GracefulShutdown:TimeoutSeconds", 30);
    options.ShutdownTimeout = TimeSpan.FromSeconds(seconds);
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddHealthChecks();
builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod
        | HttpLoggingFields.RequestPath
        | HttpLoggingFields.RequestQuery
        | HttpLoggingFields.RequestHeaders
        | HttpLoggingFields.RequestBody
        | HttpLoggingFields.ResponseStatusCode;
});

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseHttpLogging();
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
