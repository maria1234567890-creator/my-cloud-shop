using Microsoft.EntityFrameworkCore; // <-- Обязательно в самом верху!

var builder = WebApplication.CreateBuilder(args);

// Подключение к SQLite (файл catalog.db создастся автоматически)
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlite("Data Source=catalog.db"));

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/products", async (string? search, string? category, CatalogDbContext db) =>
{
    IQueryable<Product> query = db.Products;

    // Фильтр по категории: простое сравнение == (SQLite это поддерживает)
    if (!string.IsNullOrWhiteSpace(category) && !category.Equals("all", StringComparison.OrdinalIgnoreCase))
    {
        query = query.Where(p => p.Category == category);
    }

    // Поиск: используем ToLower() вместо ToLowerInvariant()
    if (!string.IsNullOrWhiteSpace(search))
    {
        var searchLower = search.Trim().ToLower();
        query = query.Where(p =>
            p.Title.ToLower().Contains(searchLower) ||
            p.Description.ToLower().Contains(searchLower));
    }

    return Results.Ok(await query.ToListAsync());
});

// 2. Получить товар по ID
app.MapGet("/api/products/{id:int}", async (int id, CatalogDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    return product is not null ? Results.Ok(product) : Results.NotFound();
});

// 3. Добавить новый товар
app.MapPost("/api/products", async (Product input, CatalogDbContext db) =>
{
    var entity = new Product(
        0, // ID сгенерирует база данных
        input.Category.Trim(),
        input.Title.Trim(),
        input.Description.Trim(),
        input.Price,
        input.InStock
    );

    db.Products.Add(entity);
    await db.SaveChangesAsync();

    return Results.Created($"/api/products/{entity.Id}", entity);
});

app.Run();

// --- МОДЕЛИ И КОНТЕКСТ ---

record Product(
    int Id,
    string Category,
    string Title,
    string Description,
    decimal Price,
    bool InStock
);

class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Начальные данные (4 товара из задания)
        modelBuilder.Entity<Product>().HasData(
            new Product(1, "Периферия", "Механическая клавиатура", "Компактная модель 75% с тактильными переключателями.", 5900m, true),
            new Product(2, "Периферия", "Беспроводная мышь", "Эргономичная мышь с бесшумными кликами и долгим зарядом.", 2490m, true),
            new Product(3, "Мониторы", "Монитор 27\" IPS", "IPS матрица, 144 Гц, время отклика 1 мс.", 18990m, true),
            new Product(4, "Аудио", "Студийные наушники", "Закрытый тип, частотный диапазон 20-20000 Гц.", 7500m, false)
        );
    }
}