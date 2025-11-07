using GestaoSeguros.PropostaService.Application.Implementacao;
using GestaoSeguros.PropostaService.Application.Interfaces;
using GestaoSeguros.PropostaService.Application.Servicos;
using GestaoSeguros.PropostaService.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Adiciona os serviços da camada de Aplicação
builder.Services.AddScoped<IPropostaAppService, PropostaAppService>();

// Adiciona os adaptadores da camada de Infraestrutura
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();

// Adicionar o DbContext
var connectionString = builder.Configuration.GetConnectionString("PropostaDbConnection");
builder.Services.AddDbContext<PropostaDbContext>(options =>
    options.UseNpgsql(connectionString));

// --- Configuração Padrão da API ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "GestaoSeguros.PropostaService", Version = "v1" });
});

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

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PropostaDbContext>();
    dbContext.Database.Migrate(); // Cria o banco e aplica os scripts
}

app.Run();
