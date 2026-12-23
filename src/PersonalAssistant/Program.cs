using Microsoft.Extensions.Hosting;
using PersonalAssistant.CrossCutting.DependencyInjection;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddAIOptions(builder.Configuration);

var host = builder.Build();

await host.RunAsync();