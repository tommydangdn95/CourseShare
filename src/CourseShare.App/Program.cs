using CourseShare.App.Infrastructure.Startup;
using CourseShare.Services.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddWebPresentation();
builder.Services.AddAuthenticationCookie();

var app = builder.Build();
await app.SeedDevelopmentDataAsync();
app.UseWebPipeline();
app.Run();
