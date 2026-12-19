using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
var connectionString = builder.Configuration.GetConnectionString("Products")
    ?? "Server=127.0.0.1;Port=3306;Database=tugas_crud_vue_dotnet;User ID=root;Password=;";
builder.Services.AddSingleton(new MySqlDataSourceBuilder(connectionString).Build());
var app = builder.Build();
app.UseCors();

// Only creates the products table if missing; the database itself must already exist.
await using (var connection = await app.Services.GetRequiredService<MySqlDataSource>().OpenConnectionAsync())
await using (var command = new MySqlCommand("""
    CREATE TABLE IF NOT EXISTS products (
      id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
      name VARCHAR(150) NOT NULL,
      code VARCHAR(50) NOT NULL,
      price DECIMAL(14,2) NOT NULL,
      stock INT NOT NULL,
      UNIQUE KEY uq_products_code (code)
    ) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci
    """, connection))
    await command.ExecuteNonQueryAsync();

var products = app.MapGroup("/api/products");
products.MapGet("/", async (MySqlDataSource db) => {
    var items = new List<Product>();
    await using var cmd = db.CreateCommand("SELECT id,name,code,price,stock FROM products ORDER BY id");
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync()) items.Add(Read(reader));
    return Results.Ok(items);
});
products.MapGet("/{id:int}", async (int id, MySqlDataSource db) => {
    var item = await Find(db, id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});
products.MapPost("/", async (ProductInput input, MySqlDataSource db) => {
    var errors = Validate(input);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    try {
        await using var cmd = db.CreateCommand("INSERT INTO products(name,code,price,stock) VALUES (@name,@code,@price,@stock); SELECT LAST_INSERT_ID();");
        Bind(cmd, input);
        var id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        return Results.Created($"/api/products/{id}", await Find(db, id));
    } catch (MySqlException ex) when (ex.Number == 1062) { return Results.Conflict(new { message = "Product code already exists." }); }
});
products.MapPut("/{id:int}", async (int id, ProductInput input, MySqlDataSource db) => {
    var errors = Validate(input);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    try {
        await using var cmd = db.CreateCommand("UPDATE products SET name=@name,code=@code,price=@price,stock=@stock WHERE id=@id");
        Add(cmd, "@id", id); Bind(cmd, input);
        await cmd.ExecuteNonQueryAsync();
        var item = await Find(db, id);
        return item is null ? Results.NotFound() : Results.Ok(item);
    } catch (MySqlException ex) when (ex.Number == 1062) { return Results.Conflict(new { message = "Product code already exists." }); }
});
products.MapDelete("/{id:int}", async (int id, MySqlDataSource db) => {
    await using var cmd = db.CreateCommand("DELETE FROM products WHERE id=@id");
    Add(cmd, "@id", id);
    return await cmd.ExecuteNonQueryAsync() == 0 ? Results.NotFound() : Results.NoContent();
});
app.Run();

static Product Read(System.Data.Common.DbDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), r.GetInt32(4));
static async Task<Product?> Find(MySqlDataSource db, int id) {
    await using var cmd = db.CreateCommand("SELECT id,name,code,price,stock FROM products WHERE id=@id");
    Add(cmd, "@id", id);
    await using var reader = await cmd.ExecuteReaderAsync();
    return await reader.ReadAsync() ? Read(reader) : null;
}
static void Add(System.Data.Common.DbCommand cmd, string name, object? value) { var p = cmd.CreateParameter(); p.ParameterName = name; p.Value = value ?? DBNull.Value; cmd.Parameters.Add(p); }
static void Bind(System.Data.Common.DbCommand cmd, ProductInput p) {
    Add(cmd, "@name", p.Name!.Trim()); Add(cmd, "@code", p.Code!.Trim());
    Add(cmd, "@price", p.Price); Add(cmd, "@stock", p.Stock);
}
static Dictionary<string, string[]> Validate(ProductInput p) {
    var e = new Dictionary<string, string[]>();
    if (string.IsNullOrWhiteSpace(p.Name) || p.Name.Trim().Length > 150) e["name"] = ["Name is required and must be at most 150 characters."];
    if (string.IsNullOrWhiteSpace(p.Code) || p.Code.Trim().Length > 50) e["code"] = ["Code is required and must be at most 50 characters."];
    if (p.Price is null || p.Price < 0 || p.Price > 999999999999.99m || decimal.Round(p.Price.Value, 2) != p.Price) e["price"] = ["Price must be between 0 and 999999999999.99 with at most two decimal places."];
    if (p.Stock is null || p.Stock < 0) e["stock"] = ["Stock must be a non-negative integer."];
    return e;
}
record Product(int Id, string Name, string Code, decimal Price, int Stock);
record ProductInput(string? Name, string? Code, decimal? Price, int? Stock);
