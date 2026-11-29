using ApiTarefas.Data;
using ApiTarefas.Repositories;
using ApiTarefas.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// EF Core com SQLite, usando a connection string do appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Injeção de dependência: Scoped = uma instância por requisição (como o AppDbContext)
builder.Services.AddScoped<IPlanoRepository, PlanoRepositoryEf>();
builder.Services.AddScoped<IAlunoRepository, AlunoRepositoryEf>();
builder.Services.AddScoped<IPlanoService, PlanoService>();
builder.Services.AddScoped<IAlunoService, AlunoService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();