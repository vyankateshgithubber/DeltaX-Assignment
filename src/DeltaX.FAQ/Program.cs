using Microsoft.EntityFrameworkCore;
using DeltaX.FAQ.Data;
using DeltaX.FAQ.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DeltaX FAQ API", Version = "v1" });
});

var conn = builder.Configuration.GetConnectionString("Default") ?? "Host=localhost;Port=5432;Database=deltax_faq;Username=postgres;Password=postgres";
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(conn));

builder.Services.AddHttpClient<IAIService, StubAIService>();

var app = builder.Build();

// Enable Swagger UI for development and quick testing of controllers
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "DeltaX FAQ v1"));

// Enable serving static files (index.html, CSS, JS)
app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Map root path to index.html
app.MapFallbackToFile("index.html");

app.Run();