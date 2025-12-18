using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc; // Necessário para AddControllers
using ApiEmpresasFuncionarios.Data;
// Remover as diretivas using e registros relacionados aos filtros e conversores personalizados antigos
// using ApiEmpresasFuncionarios.Converters;
// using ApiEmpresasFuncionarios.SwaggerFilters;

var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços ao contêiner.
builder.Services.AddEndpointsApiExplorer();

// Adiciona o Swagger Gen
builder.Services.AddSwaggerGen(); // Removido: .AddSwaggerGen(options => { options.EnableAnnotations(); options.OperationFilter<RemovePropertyFromOperationFilter>(); })

// Configuração do Entity Framework com MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// --- Atualização para adicionar os controllers e configurar JSON para lidar com ciclos ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Configura o serializador para preservar referências e evitar ciclos
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        // Outras opções de serialização podem ser adicionadas aqui se necessário
        // Ex: options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

var app = builder.Build();

// Configuração do pipeline de requisições HTTP.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers(); // Mapeia os controllers definidos

app.Run();