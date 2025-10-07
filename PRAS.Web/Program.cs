using PRAS.Web.Extensions;
using PRAS.Web.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDatabase(builder.Configuration)
    .AddIdentityAuth()
    .AddLocalizationAndMvc();

var app = builder.Build();

app.UseRequestLocalizationSetup()
   .UseDefaultPipelineAndRoutes();

await DbSeeder.SeedAdminAsync(app.Services);
app.Run();
