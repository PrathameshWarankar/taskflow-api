using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<AzureSqlTokenProvider>();
builder.Services.AddDbContext<TaskFlowDbContext>((serviceProvider, options) =>
{
    var tokenProvider = serviceProvider.GetRequiredService<AzureSqlTokenProvider>();
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    var conn = new SqlConnection(connectionString)
    {
        AccessToken = tokenProvider.GetToken() 
    };

    options.UseSqlServer(conn, sqlOptions =>
        sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null));
});

builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
