using CQRS_CODE;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<ICCategory, RepCOM_Category>();
builder.Services.AddScoped<IQCategory, Rep_QueryCategory>();
builder.Services.AddScoped<ICategoryCommand, CategoryCommandService>();
builder.Services.AddScoped<ICategoryQuery, CategoryQueryService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var categories = app.MapGroup("/api/categories").WithTags("Categories");

categories.MapGet("/", async (ICategoryQuery query) =>
    Results.Ok(await query.GetAllCategoriesAsync()));

categories.MapGet("/{id:int}", async (int id, ICategoryQuery query) =>
{
    var category = await query.GetCategoryByIdAsync(id);
    return category is null ? Results.NotFound() : Results.Ok(category);
});

categories.MapPost("/", async (CreateCategoryDTO dto, ICategoryCommand command) =>
{
    var created = await command.AddCategoryAsync(dto);
    return Results.Created($"/api/categories/{created.Id}", created);
});

categories.MapPut("/{id:int}", async (int id, CreateCategoryDTO dto, ICategoryCommand command) =>
{
    var updated = await command.UpdateCategoryAsync(id, dto);
    return updated is null ? Results.NotFound() : Results.Ok(updated);
});

categories.MapDelete("/{id:int}", async (int id, ICategoryCommand command) =>
{
    var deleted = await command.DeleteCategoryAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();
