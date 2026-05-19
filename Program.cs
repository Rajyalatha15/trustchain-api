using Serilog;
using TrustChain.API.Extensions;
using TrustChain.API.Middleware;
using TrustChain.API.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// ── Serilog ─────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/trustchain-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// ── Register All Services via Extensions ─────────────────
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();
builder.Services.AddValidators();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCorsPolicy();
builder.Services.AddControllers();

var app = builder.Build();
app.UseCors("AllowAngular");
// ── Middleware Pipeline (ORDER MATTERS) ──────────────────
app.UseMiddleware<ExceptionMiddleware>();        // 1. Handle errors
if (!app.Environment.IsDevelopment())
    app.UseMiddleware<RequestLoggingMiddleware>();// 2. Log requests
app.UseHttpsRedirection();                       // 3. HTTPS
app.UseCors("AngularApp");                       // 4. CORS
app.UseAuthentication();                         // 5. Who are you?
app.UseAuthorization();                          // 6. What can you do?
app.MapControllers();                            // 7. Route to controllers

// ── Auto-run Migrations on Startup ───────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TrustChainDbContext>();
    db.Database.Migrate();
}

app.Run();