using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClinSim;
using ClinSim.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<ScenarioProvider>();

builder.Services.AddScoped<AnatomyCatalogService>();

builder.Services.AddScoped<AnatomyStageService>();
builder.Services.AddScoped<BodyService>();
builder.Services.AddScoped<CaseService>();

builder.Services.AddScoped<BedsideDataService>();

builder.Services.AddScoped<PhysiologyEngine>();

builder.Services.AddScoped<OfflineStorageService>();
builder.Services.AddScoped<LowDataModeService>();

// Accounts, classes and sync (Phase 23). They do nothing until wwwroot/data/backend.json is filled in.
builder.Services.AddScoped<BackendClient>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<SyncService>();
builder.Services.AddScoped<ContentService>();

builder.Services.AddScoped<IAiCompanion, CurriculumGroundedAiCompanion>();

builder.Services.AddScoped<SpacedRepetitionService>();

builder.Services.AddSingleton<PnleService>();

builder.Services.AddSingleton<ILearnerModel, LearnerModelService>();

await builder.Build().RunAsync();
