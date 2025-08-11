
using BL.Service;
using BL.Service.EmployeeService;
using BL.Service.SkillService;
using BL.Service.TaskService;
using DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace OnionArchitecture
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var conString = builder.Configuration.GetConnectionString("DataBase") ??
            throw new InvalidOperationException("Connection string DataBase not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {

                options.UseSqlServer(conString);
                options.EnableSensitiveDataLogging(true);


            });
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddTransient<IDepartmentService, DepartmentService>();
            builder.Services.AddTransient<IEmployeeService, EmployeeService>();
            builder.Services.AddTransient<ITaskService, TaskService>();
            builder.Services.AddTransient<ISkillService, SkillService>();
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
        }
    }
}
