using CourseShare.App.Infrastructure.Startup;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddPersistence(builder.Configuration)
    .AddIdentityWithCookies()
    .AddWebPresentation()
    .AddSessionState()
    .AddApplicationServices(builder.Configuration, builder.Environment);

var application = builder.Build();

application.EnsureStorageDirectories();

if (application.Environment.IsDevelopment())
{
    await application.InitializeDatabaseAsync();
}

application.UseCourseSharePipeline();
application.MapCourseShareRoutes();

application.Run();
