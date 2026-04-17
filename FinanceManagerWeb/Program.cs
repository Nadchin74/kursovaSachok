using FinanceManagerWeb.Data;
using FinanceManagerWeb.Repositories;
using FinanceManagerWeb.Services; // Підключаємо папку з нашими правилами
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Налаштування бази даних (Entity Framework Core)
// Важливо: тут вказано UseSqlServer (або UseSqlite), залиш той варіант, який був у тебе раніше!
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
    // Якщо ти використовував SQLite, то рядок вище має бути таким: 
    // options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Додаємо підтримку MVC (Контролери та Вигляди)
builder.Services.AddControllersWithViews();

// 3. === НАШІ РЕПОЗИТОРІЇ === (Доступ до бази даних)
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IPiggyBankRepository, PiggyBankRepository>();

// 4. === НАШІ РОЗУМНІ ПРАВИЛА (Smart Triggers / Observer) ===
builder.Services.AddScoped<ISmartRule, BadHabitTaxRule>();
// Коли в майбутньому ти створиш нове правило (наприклад, CashbackRule), ти просто додаси ще один рядок:
// builder.Services.AddScoped<ISmartRule, CashbackRule>();


var app = builder.Build();

// 5. Налаштування HTTP-конвеєра (Pipeline)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 6. Налаштування стандартного маршруту (маршрут за замовчуванням - на Дашборд)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();