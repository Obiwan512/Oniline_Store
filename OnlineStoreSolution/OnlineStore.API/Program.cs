using Microsoft.EntityFrameworkCore;
using OnlineStore.Infrastructure.Data;
using OnlineStore.Domain;

var builder = WebApplication.CreateBuilder(args);

// 1. Register the Database Context
builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Add Controller support
builder.Services.AddControllers();

// 3. Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- IMAGE SUPPORT START ---
// This allows the browser to access files in the wwwroot folder
app.UseStaticFiles();
// --- IMAGE SUPPORT END ---

app.UseRouting();

// Enable CORS
app.UseCors("AllowAll");

app.UseAuthorization();

// 4. Map the Controllers
app.MapControllers();

app.Run();