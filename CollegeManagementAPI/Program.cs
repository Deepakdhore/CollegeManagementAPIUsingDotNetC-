using CollegeManagementAPI.Data;
using CollegeManagementAPI.Filters;
using CollegeManagementAPI.Services.studentServices;
using CollegeManagementAPI.Services.notificationService;
using Microsoft.EntityFrameworkCore;
using CollegeManagementAPI.Services.mailService;
using CollegeManagementAPI.Interfaces;
using CollegeManagementAPI.Extensions;
using CollegeManagementAPI.Services.courseServices;
using Microsoft.Extensions.DependencyInjection;
using CollegeManagementAPI.AutoMappers;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

builder.Services.AddFilters();
builder.Services.AddCaching();
builder.Services.AddCollegeServices();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(MappingProfile).Assembly);
});

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof().Assembly);
});

builder.Services.AddSwaggerGen();


var app = builder.Build();


// Configure the HTTP request pipeline.
app.AddEventSubscriptions();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAppBuilderExtention();
//app.UseHttpsRedirection();

//app.UseAuthorization();



app.MapControllers();

app.Run();
