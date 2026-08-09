using Microsoft.EntityFrameworkCore;
using RoguesGallery.Api.Data;
using RoguesGallery.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Banco de dados ────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Serviços ──────────────────────────────────────────────────────
builder.Services.AddHttpClient<MarvelService>();
builder.Services.AddScoped<ImageService>();

// ── API ───────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Spider-Man Rogues Gallery API", Version = "v1" });
});

// ── CORS — React dev server (Vite porta 5173) ─────────────────────
builder.Services.AddCors(opt => opt.AddPolicy("ReactApp", policy =>
    policy.WithOrigins(
        builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
        ?? ["http://localhost:5173"])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// ── Seed do banco ─────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    await SeedData.SeedAsync(scope.ServiceProvider);
}

// ── Pipeline ──────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("ReactApp");
app.UseStaticFiles();       // serve wwwroot/images/viloes/*
app.UseAuthorization();
app.MapControllers();

app.Run();
