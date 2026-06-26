using ITISystem.Data;
using ITISystem.Models;
using ITISystem.Repository.CourseRepos;
using ITISystem.Repository.DepartmentRepos;
using ITISystem.Repository.InstructorRepos;
using ITISystem.Repository.TraineeRepos;
using Microsoft.EntityFrameworkCore;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace ITISystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // 2) built in service and need to be registered
            builder.Services.AddSession(option => option.IdleTimeout = TimeSpan.FromMinutes(33));

            // 2) built in service and need to be registered
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));


            // Add services to the container.
            // 1) built in and already registered
            // 2) built in service and need to be registered "optional"
            builder.Services.AddControllersWithViews();
            // 3) custom service (u build interface and its class) and definitly need to be registered
            // قبل البيلدر ما يعمل بيلد هنحط الكاستوم سيرفيسز بتاعتنا
            builder.Services.AddScoped<ICourseRepo, CourseRepository>();
            builder.Services.AddScoped<IDepartmentRepo, DepartmentRepository>();
            builder.Services.AddScoped<IInstructorRepo, InstructorRepository>();
            builder.Services.AddScoped<ITraineeRepo, TraineeReposetory>();

            var app = builder.Build();

            // Configure the HTTP request pipeline. //Middlewares
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();
            app.UseSession();

            app.MapStaticAssets();
            //app.MapControllerRoute(
            //    name: "Result",
            //    pattern: "Result/{TraId:guid}/{crsId:guid}",
            //    defaults: new { controller = "Trainee", Action = "Result"});
                
                

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
