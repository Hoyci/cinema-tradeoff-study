using System.Text.Json.Serialization;
using Catalog.Infrastructure;
using Inventory.Infrastructure;
using Microsoft.AspNetCore.HttpLogging;
using Shared.Api.ExceptionHandling;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<HostOptions>(options =>
{
    var seconds = builder.Configuration.GetValue("GracefulShutdown:TimeoutSeconds", 30);
    options.ShutdownTimeout = TimeSpan.FromSeconds(seconds);
});

// Mantém o sufixo Async no nome das actions, para CreatedAtAction(nameof(...Async)) achar a rota.
builder.Services.AddControllers(options => options.SuppressAsyncSuffixInActionNames = false)
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddAppExceptionHandling();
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

builder.Services.AddCatalogModule(builder.Configuration);
builder.Services.AddInventoryModule(builder.Configuration);

var app = builder.Build();

app.UseHttpLogging();
app.UseExceptionHandler();
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
