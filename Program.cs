using Microsoft.EntityFrameworkCore;
using Contacts.Data;
using Contacts.Models;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Добавление контроллеров в контейнер
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(); // Для работы с JSON в контроллерах

// Регистрация базы данных
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Инициализация базы данных
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Автоматическое применение миграций
        context.Database.Migrate();

        // Добавление тестовых данных
        if (!context.Contacts.Any())
        {
            context.Contacts.AddRange(
                new Contact { Name = "Иван Иванов", MobilePhone = "+375291234567", JobTitle = "Программист", BirthDate = DateTime.SpecifyKind(new DateTime(1990, 5, 15), DateTimeKind.Utc) },
                new Contact { Name = "Мария Петрова", MobilePhone = "+375332345678", JobTitle = "Дизайнер", BirthDate = DateTime.SpecifyKind(new DateTime(1985, 8, 22), DateTimeKind.Utc) }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка при инициализации базы данных");
    }
}

// Настройка HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Contacts}/{action=Index}/{id?}");

app.Run();
