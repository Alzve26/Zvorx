using Microsoft.EntityFrameworkCore;
using Zvorx.Infrastructure;
using Zvorx.Infrastructure.Data;

namespace Zvorx
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // Подключение конфигурации в файл appsettings.json
            IConfigurationBuilder configBuild = new ConfigurationBuilder()
                .SetBasePath(builder.Environment.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            // Оборачивание секции Project в объективную
            IConfiguration configuration = configBuild.Build();
            builder.Services.Configure<AppConfig>(configuration.GetSection("Project"));

            // Регистрация DbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Подключаем функционал контроллеров
            builder.Services.AddControllersWithViews();

            // Сборка конфигурации
            WebApplication app = builder.Build();

            // Инициализация базы данных
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await context.Database.MigrateAsync();
                
                // Заполнение начальными данными
                await SeedData.InitializeAsync(context);
            }

            //! Порядок следования middleware очень важен, они будут выполняться согласно ему !

            // Подключение использования сторонних файлов (js, css, любых)
            app.UseStaticFiles();

            // Подключение системы маршрутизации
            app.UseRouting();

            // Регистрация нужных маршрутов
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}