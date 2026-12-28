using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RESTfulAPI.Data;
using RESTfulAPI.Entities;
using RESTfulAPI.Repositories;
using RESTfulAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Base de dados ----------
// A MESMA base de dados da Gestão de Alojamentos (MyHotelsDB).
// A API não tem migrations: o esquema pertence à Gestão de Alojamentos.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------- 2. Identity ----------
// O Identity é usado para validar credenciais e gerir utilizadores/roles.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// ---------- 3. Autenticação JWT ----------
// O enunciado exige Identity E JWT: o Identity valida o utilizador, o JWT
// é o que viaja em cada pedido depois do login.
var chave = builder.Configuration["Jwt:Chave"]
    ?? throw new InvalidOperationException("Falta a chave Jwt:Chave no appsettings.json.");

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Emissor"],
            ValidAudience = builder.Configuration["Jwt:Publico"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

// ---------- 4. Camadas ----------
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<IAlojamentoRepositorio, AlojamentoRepositorio>();
builder.Services.AddScoped<ITipoAlojamentoRepositorio, TipoAlojamentoRepositorio>();
builder.Services.AddScoped<IModoRepositorio, ModoRepositorio>();
builder.Services.AddScoped<IReservaRepositorio, ReservaRepositorio>();
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IAlojamentoService, AlojamentoService>();
builder.Services.AddScoped<ILookupsService, LookupsService>();
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddControllers();

// ---------- 5. CORS ----------
// A app MAUI e a app Web correm noutra origem (o Dev Tunnel), por isso
// o browser recusa os pedidos sem esta política.
builder.Services.AddCors(options =>
{
    options.AddPolicy("MyHotels", politica => politica
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

// ---------- 6. Swagger ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MyHotels API",
        Version = "v1",
        Description = "API RESTful da cadeia de hotéis e aparthotéis MyHotels."
    });

    // Botão "Authorize" no Swagger, para colar o token JWT e testar
    // os endpoints protegidos (o enunciado exige testes no Swagger).
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Escreva apenas o token. O prefixo «Bearer » é acrescentado automaticamente."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ---------- 7. Pipeline ----------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyHotels API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors("MyHotels");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ---------- 8. Verificar a base de dados ----------
if (!await VerificacaoBaseDados.ExecutarAsync(app))
{
    return;
}

// ---------- 9. Criar os roles se ainda não existirem ----------
// A base de dados é criada pela Gestão de Alojamentos; aqui só se garante
// que os roles existem, para o registo de clientes poder atribuir "Cliente".
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    foreach (var role in new[] { "Admin", "Funcionario", "Cliente" })
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

app.Run();
