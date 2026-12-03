using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RecruitMind.Application.Interfaces;
using RecruitMind.Application.Services;
using RecruitMind.Infrastructure.Auth;
using RecruitMind.Infrastructure.Persistence;
using RecruitMind.Infrastructure.Repositories;
using RecruitMind.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Banco de Dados PostgreSQL com Entity Framework Core
builder.Services.AddDbContext<RecruitMindDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Injeção de Dependência (SOLID - Dependency Inversion)
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IVagaRepository, VagaRepository>();
builder.Services.AddScoped<IVagaService, VagaService>();
builder.Services.AddScoped<ICandidaturaRepository, CandidaturaRepository>();
builder.Services.AddScoped<ICandidaturaService, CandidaturaService>();
builder.Services.AddScoped<IPipelineRepository, PipelineRepository>();
builder.Services.AddScoped<IPipelineService, PipelineService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddSingleton<IArquivoStorage, LocalArquivoStorage>();
builder.Services.AddSingleton<IExtratorTextoService, ExtratorTextoService>();
builder.Services.AddSingleton<IAnaliseIaService, AnaliseIaService>();
builder.Services.AddSingleton<IFilaProcessamento, FilaProcessamento>();
builder.Services.AddHostedService<ProcessamentoCurriculoWorker>();

// 3. Autenticação JWT
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Chave JWT não configurada.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "RecruitMind",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "RecruitMind.Frontend",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

// 4. Controllers e Swagger com suporte a Token Bearer
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token JWT gerado no login."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// 5. CORS permitindo o Frontend local e a URL de produção (FRONTEND_URL)
var frontendUrl = builder.Configuration["FRONTEND_URL"];
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendLocal", policy =>
    {
        var origens = string.IsNullOrWhiteSpace(frontendUrl)
            ? new[] { "http://localhost:5173" }
            : new[] { "http://localhost:5173", frontendUrl.TrimEnd('/') };

        policy.WithOrigins(origens)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Aplica migrations automaticamente ao iniciar (facilita deploy em nuvem)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RecruitMindDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("FrontendLocal");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
