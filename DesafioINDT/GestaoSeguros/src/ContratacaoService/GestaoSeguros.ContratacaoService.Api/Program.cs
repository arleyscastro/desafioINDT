using GestaoSeguros.ContratacaoService.Application.Implementacao;
using GestaoSeguros.ContratacaoService.Application.Interfaces;
using GestaoSeguros.ContratacaoService.Application.Servicos;
using GestaoSeguros.ContratacaoService.Infrastructure.Adaptador;
using GestaoSeguros.ContratacaoService.Infrastructure.Persistencia;
using GestaoSeguros.ContratacaoService.Infrastructure.Repositorio;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Injeção de Dependência do Serviço
builder.Services.AddScoped<IContratacaoAppService, ContratacaoAppService>();

// 2. Injeção de Dependência do Repositório (Adapter DB)
builder.Services.AddScoped<IContratacaoRepository, ContratacaoRepository>(); // Crie esta classe
builder.Services.AddDbContext<ContratacaoDbContext>(options => // Crie este DbContext
    options.UseNpgsql(builder.Configuration.GetConnectionString("ContratacaoDbConnection")));

// 3. Injeção de Dependência do Adapter HTTP
builder.Services.AddScoped<IPropostaServiceAdapter, HttpPropostaServiceAdapter>();

// 4. Configuração do HttpClientFactory (para comunicação)
builder.Services.AddHttpClient("PropostaService", client =>
{
    // URL base do outro microserviço.
    // Usaremos a URL do Docker Compose mais tarde.
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:PropostaService"]
                                ?? "http://localhost:5001");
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

app.Run();
