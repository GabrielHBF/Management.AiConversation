using Google.GenAI.Types;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PersonalAssistant.Application.Agents;
using PersonalAssistant.CrossCutting.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", false, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services
    .AddAIOptions(builder.Configuration)
    .AddSingleton<PersonalAssistantAgent>();

using var host = builder.Build();

var assistant = host.Services.GetRequiredService<PersonalAssistantAgent>();

await assistant.StartAsync();