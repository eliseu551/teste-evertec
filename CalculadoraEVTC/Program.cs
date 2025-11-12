using CalculadoraEVTC.Data;
using CalculadoraEVTC.Models;
using CalculadoraEVTC.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Calculadora EVTC API",
        Version = "v1",
        Description = "API para cálculo de investimentos com indexador pós-fixado"
    });
});

// Configure Entity Framework with SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=CalculadoraEVTC.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// Register services
builder.Services.AddScoped<IBusinessDayService, BusinessDayService>();
builder.Services.AddScoped<ICalculoService, CalculoService>();

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("Criando banco de dados...");
        context.Database.EnsureCreated();
        logger.LogInformation("Banco de dados criado com sucesso.");
        
        logger.LogInformation("Populando banco de dados...");
        SeedDatabase(context, logger);
        logger.LogInformation("Banco de dados populado com sucesso.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erro ao criar/popular banco de dados");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();

// Seed database with initial data
static void SeedDatabase(ApplicationDbContext context, ILogger logger)
{
    try
    {
        var count = context.Cotacoes.Count();
        logger.LogInformation($"Banco de dados contém {count} registro(s) de cotação.");
        
        if (count > 0)
        {
            logger.LogInformation("Banco de dados já possui dados. Pulando seed.");
            return; // Database already seeded
        }

        logger.LogInformation("Iniciando inserção de dados...");
        var cotacoes = new List<Cotacao>
        {
            new Cotacao { Id = 1, Data = new DateTime(2025, 1, 1), Indexador = "SQI", Valor = 10.50m },
            new Cotacao { Id = 2, Data = new DateTime(2025, 1, 2), Indexador = "SQI", Valor = 10.50m },
            new Cotacao { Id = 3, Data = new DateTime(2025, 1, 3), Indexador = "SQI", Valor = 10.50m },
            new Cotacao { Id = 6, Data = new DateTime(2025, 1, 6), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 7, Data = new DateTime(2025, 1, 7), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 8, Data = new DateTime(2025, 1, 8), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 9, Data = new DateTime(2025, 1, 9), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 10, Data = new DateTime(2025, 1, 10), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 13, Data = new DateTime(2025, 1, 13), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 14, Data = new DateTime(2025, 1, 14), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 15, Data = new DateTime(2025, 1, 15), Indexador = "SQI", Valor = 12.25m },
            new Cotacao { Id = 16, Data = new DateTime(2025, 1, 16), Indexador = "SQI", Valor = 9.00m },
            new Cotacao { Id = 17, Data = new DateTime(2025, 1, 17), Indexador = "SQI", Valor = 9.00m },
            new Cotacao { Id = 20, Data = new DateTime(2025, 1, 20), Indexador = "SQI", Valor = 9.00m },
            new Cotacao { Id = 21, Data = new DateTime(2025, 1, 21), Indexador = "SQI", Valor = 7.75m },
            new Cotacao { Id = 22, Data = new DateTime(2025, 1, 22), Indexador = "SQI", Valor = 7.75m },
            new Cotacao { Id = 23, Data = new DateTime(2025, 1, 23), Indexador = "SQI", Valor = 7.75m },
            new Cotacao { Id = 24, Data = new DateTime(2025, 1, 24), Indexador = "SQI", Valor = 7.75m },
            new Cotacao { Id = 27, Data = new DateTime(2025, 1, 27), Indexador = "SQI", Valor = 8.25m },
            new Cotacao { Id = 28, Data = new DateTime(2025, 1, 28), Indexador = "SQI", Valor = 8.25m },
            new Cotacao { Id = 29, Data = new DateTime(2025, 1, 29), Indexador = "SQI", Valor = 8.25m },
            new Cotacao { Id = 30, Data = new DateTime(2025, 1, 30), Indexador = "SQI", Valor = 8.25m },
            new Cotacao { Id = 31, Data = new DateTime(2025, 1, 31), Indexador = "SQI", Valor = 8.25m }
        };

        context.Cotacoes.AddRange(cotacoes);
        var saved = context.SaveChanges();
        logger.LogInformation($"Inseridos {saved} registro(s) de cotação com sucesso.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erro ao popular banco de dados");
        throw;
    }
}

