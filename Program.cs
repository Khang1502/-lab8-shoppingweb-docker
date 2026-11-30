using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapGet("/database", async () =>
{
    var connectionString =
        builder.Configuration.GetConnectionString(
            "DefaultConnection");

    await using var connection =
        new SqlConnection(connectionString);

    await connection.OpenAsync();

    await using var command =
        new SqlCommand("SELECT DB_NAME()", connection);

    var database = await command.ExecuteScalarAsync();

    return Results.Json(new
    {
        Status = "Ket noi SQL Server thanh cong",
        Application = "ShoppingWeb",
        Framework = "ASP.NET Core MVC 8.0",
        Database = database?.ToString()
    });
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();