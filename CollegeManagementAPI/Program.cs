using CollegeManagementAPI.Data;
using CollegeManagementAPI.Filters;
using CollegeManagementAPI.Services.studentServices;
using CollegeManagementAPI.Services.notificationService;
using Microsoft.EntityFrameworkCore;
using CollegeManagementAPI.Services.mailService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

builder.Services.AddControllers(options =>
{
    options.Filters.Add<LogActionFilter>();
});

builder.Services.AddControllers(options =>
{
    options.Filters.Add<RequestTimingResourceFilter>();
});

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ResponseLoggingResultFilter>();
});

//builder.Services.AddScoped<LogActionFilter>();
//builder.Services.AddScoped<RequestTimingResourceFilter>();
//builder.Services.AddScoped<ResponseLoggingResultFilter>();

builder.Services.AddSingleton<StudentServices>(); 
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddSingleton<EmailService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<HomeCacheFilter>();

//builder.Services.AddControllers(options =>
//{
//    options.Filters.Add<HomeCacheFilter>();
//});

var app = builder.Build();

var eventService = app.Services.GetRequiredService<StudentServices>();
var notifier = app.Services.GetRequiredService<NotificationService>();
var emailer = app.Services.GetRequiredService<EmailService>();

///////// actual subcription and unsubscription ////
eventService.StudentCreated += notifier.OnStudentCreated;
eventService.StudentCreated += emailer.OnStudnetedCreated;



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
