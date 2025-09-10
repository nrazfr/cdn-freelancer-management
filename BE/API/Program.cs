using Microsoft.OpenApi.Models;
using API.Endpoints;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS setup
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy.WithOrigins("http://localhost:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Swagger setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Freelancer API",
        Version = "v1",
        Description = "CDN Freelancer Management"
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend"); // 🔧 Add this before endpoints

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Freelancer API v1");
        c.RoutePrefix = string.Empty; // Swagger loads at "/"
    });
}

app.UseHttpsRedirection();

// Root healthcheck
app.MapGet("/", () => Results.Ok("Freelancer API is running 🚀"));

// Register freelancer endpoints (separate file)
app.MapFreelancerEndpoints();

app.Run();

