using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Options;
using Schema_to_POCO.Api.Extensions;
using Schema_to_POCO.Application.Common;
using Schema_to_POCO.Application.Ioc;
using Schema_to_POCO.Infrastructure.Ioc;
using Schema_to_POCO.SqlServer.Domain.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("ApiSettings"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


builder.Services.AddDbContext<dbContext>((serviceProvider, options) =>
{
var settings = serviceProvider
    .GetRequiredService<IOptions<AppSettings>>();

options.UseSqlServer(settings.Value.SqlDBConnString);
});

var app = builder.Build();

app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
app.MapOpenApi();
}

if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowReact");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();


public partial class Program
{
}