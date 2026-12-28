using GestaoAlojamentos;
using GestaoAlojamentos.Components;
using GestaoAlojamentos.Components.Account;
using GestaoAlojamentos.Data;
using GestaoAlojamentos.Interfaces;
using GestaoAlojamentos.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Base de dados ----------
// ApplicationDbContext vive num pool: as páginas pedem contextos novos
// através de IDbContextFactory, para não partilharem o mesmo contexto.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ---------- 2. Identity ----------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
// As páginas de conta que enviam emails precisam deste serviço. Este não envia nada (como no template).
builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

// ---------- 3. Serviços da aplicação ----------
builder.Services.AddScoped<IImagensService, ImagensService>();
builder.Services.AddScoped<IMensagensService, MensagensService>();
builder.Services.AddScoped<IReservasService, ReservasService>();
builder.Services.AddScoped<IUtilizadoresService, UtilizadoresService>();

// ---------- 4. Configuração da aplicação ----------
builder.Services.Configure<AppConfig>(builder.Configuration.GetSection("AppConfig"));

// ---------- 5. Razor Components ----------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// ---------- 6. Pipeline ----------
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseStaticFiles();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

// ---------- 7. Criar roles, administrador e dados de exemplo ----------
// Corre uma vez, no arranque. CreateScope() é obrigatório: os serviços com
// scoped (como o ApplicationDbContext) não podem ser resolvidos no scope raiz.
using (var scope = app.Services.CreateScope())
{
    await Inicializacao.CriaRolesEAdministradorAsync(scope.ServiceProvider);
}

app.Run();
