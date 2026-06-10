using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RestZea.Models;


var builder = WebApplication.CreateBuilder(args);

// CORS 1
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddControllers();

// Dependency Injection RepoList
//builder.Services.AddSingleton<IZeaProductsRepository>(
//    new ZeaProductsRepository(true));


// Dependency Injection RepoDatabase
builder.Services.AddDbContext<ZeaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IZeaProductsRepository, ZeaProductsRepositoryDatabase>();

builder.Services.AddEndpointsApiExplorer();
//swagger
builder.Services.AddSwaggerGen();

var app = builder.Build();

//swagger
app.UseSwagger();
app.UseSwaggerUI();

//cors
app.UseCors("AllowAll");

app.MapControllers();

app.Run();