using LoginEngine.API;
using LoginEngine.Common.Configuration;
using Microsoft.Data.SqlClient;
using Serilog;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddLogging();
builder.Services.AddHttpContextAccessor();

#region Connection String

var environment = builder.Environment;
var connectionString = environment.IsProduction()
    ? builder.Configuration.GetConnectionString("AuthConnectionLive")
    : builder.Configuration.GetConnectionString("AuthConnection");

Log.Information("ASPNETCORE_ENVIRONMENT = {Env}", environment.EnvironmentName);
Log.Information("Using connection string: {Connection}", connectionString);

builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(connectionString));

#endregion

builder.Services.AddApiSecurity(builder.Configuration);

builder.Services.AddAuthorization();
builder.Services.WithRegisterServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();