using WeatherApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
DotNetEnv.Env.Load("../.env");
builder.Services.AddControllers();
builder.Services.AddSingleton<IWeatherService, WeatherService>();

// Alert services
builder.Services.AddSingleton<IAlertService, AlertService>();
builder.Services.AddSingleton<IDeviceRegistrationService, DeviceRegistrationService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();
builder.Services.AddSingleton<ILocationMatchingService, LocationMatchingService>();

// Background service for polling alerts and dispatching notifications
builder.Services.AddHostedService<AlertPollingService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
// }
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Weather API V1");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
