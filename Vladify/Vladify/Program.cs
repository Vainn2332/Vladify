using Vladify.Config;
using Vladify.DataAccess.Extensions;
using Vladify.Extensions;

EnvLoader.LoadEnvVariables();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddAppServices(builder.Configuration);

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();
await app.Services.EnsureBucketExistenceAsync();

if (app.Environment.IsDevelopment())
{
    await app.Services.SeedDatabaseAsync(CancellationToken.None);

    app.UseNetworkDelay();

    app.MapOpenApi();

    app.MapScalar(builder.Configuration);
}

app.UseGlobalExceptionHandler();

app.UseCors("FrontendPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }