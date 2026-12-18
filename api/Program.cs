using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;

// Starts the Azure Functions host. Every class with a [Function] method is picked up automatically.
var builder = FunctionsApplication.CreateBuilder(args);

builder.Build().Run();
