using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using YANAgrigorieva_kt_42_22.Database;

var builder = WebApplication.CreateBuilder(args);
var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();

try
{
    // УБРАЛИ ЭТУ СТРОКУ ↓
    // builder.Logging.ClearProviders();

    builder.Host.UseNLog(); // ← Добавляем NLog

    // Add services to the container.
    builder.Services.AddControllers(); // ← Добавьте это!
    builder.Services.AddAuthorization();

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddDbContext<TeacherDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw; 
}
finally
{
    LogManager.Shutdown();
}