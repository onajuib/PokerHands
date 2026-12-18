using FluentValidation;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PokerHands.Bll;

// Starts the Azure Functions host. Every class with a [Function] method is picked up automatically.
var builder = FunctionsApplication.CreateBuilder(args);

builder.Services.AddSingleton<IValidator<PlayerHand>, PlayerHandValidator>();
builder.Services.AddSingleton<IValidator<PokerHandsRequest>, PokerHandsRequestValidator>();

builder.Build().Run();
