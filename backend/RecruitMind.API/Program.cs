using Microsoft.EntityFrameworkCore;
using RecruitMind.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// 1. Registra o Banco de Dados PostgreSQL com Entity Framework Core
builder.Services.AddDbContext<RecruitMindDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registra os Controllers e o Swagger (documentação visual da API)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Aqui e a configuracao do CORS permitindo que o Frontend (Vite/React) acesse a API
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendLocal", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3. Ativa a regra de CORS antes de mapear os Controllers
app.UseCors("FrontendLocal");

app.UseAuthorization();

app.MapControllers();

app.Run();