using System.Text.Json;
using Azure.Core.Serialization;
using FluentValidation;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PokerHands.Bll.Models;
using PokerHands.Bll.Services;
using PokerHands.Bll.Validation;

// Starts the Azure Functions host. Every class with a [Function] method is picked up automatically.
var builder = FunctionsApplication.CreateBuilder(args);

builder.Services.Configure<WorkerOptions>(o => o.Serializer = new JsonObjectSerializer(JsonSerializerOptions.Web));
builder.Services.AddSingleton<IValidator<PokerHandsRequest>, PokerHandsRequestValidator>();
builder.Services.AddSingleton<IHandEvaluator, HandEvaluator>();
builder.Services.AddSingleton<IHandRanker, HandRanker>();

builder.Build().Run();
