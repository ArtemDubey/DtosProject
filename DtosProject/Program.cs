using DtosProject.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Додаємо підтримку контролерів та представлень (Views)
builder.Services.AddControllersWithViews();

// 2. РЕЄСТРАЦІЯ СЕРВІСУ
// Використовуємо AddSingleton, щоб список клієнтів (List<Client>) 
// зберігався в пам'яті сервера протягом усього часу роботи програми.
builder.Services.AddSingleton<ClientService>();

var app = builder.Build();

// Налаштування обробки помилок та статичних файлів (css, js)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 3. НАЛАШТУВАННЯ МАРШРУТІВ
// Це дозволяє запускати HomeController та його метод Index за замовчуванням
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();