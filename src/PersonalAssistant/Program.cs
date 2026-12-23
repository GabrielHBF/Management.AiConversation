using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PersonalAssistant.Application.Agents;
using PersonalAssistant.CrossCutting.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddAIOptions(builder.Configuration);
builder.Services.AddSingleton<PersonalAssistantAgent>();

using var host = builder.Build();

var assistant = host.Services.GetRequiredService<PersonalAssistantAgent>();

await assistant.StartAsync();