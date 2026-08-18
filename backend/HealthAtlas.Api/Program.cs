using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using HealthAtlas.Api.Data;
using HealthAtlas.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Banco de dados ────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Serviços ──────────────────────────────────────────────────────
builder.Services.AddScoped<ImageService>();

// ── API ───────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Health Atlas API", Version = "v1" });
});

// ── CORS — React dev server (Vite porta 5174) ─────────────────────
builder.Services.AddCors(opt => opt.AddPolicy("HealthFrontend", policy =>
    policy.WithOrigins(
        builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
        ?? ["http://localhost:5174"])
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

app.UseCors("HealthFrontend");
app.UseStaticFiles();       // serve wwwroot/images/diseases/*
app.UseAuthorization();
app.MapControllers();

app.Run();
