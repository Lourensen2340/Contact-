using Contacts.Data;
using Contacts.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        context.Database.Migrate();

        if (!context.Contacts.Any())
        {
            context.Contacts.AddRange(
                new Contact
                {
                    Name = "Иван Иванов",
                    MobilePhone = "+375291234567",
                    JobTitle = "Программист",
                    BirthDate = new DateTime(1990, 5, 15)
                },
                new Contact
                {
                    Name = "Мария Петрова",
                    MobilePhone = "+375332345678",
                    JobTitle = "Дизайнер",
                    BirthDate = new DateTime(1985, 8, 22)
                }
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