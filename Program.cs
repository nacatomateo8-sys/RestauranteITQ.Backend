using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestApi.Datos;
using RestApi.Negocio;
using RestApi.Web;
using Restaurante.Datos;
using Restaurante.Entidades;
using System.Text;

// En tu PC lee el .env; en producción usa variables de entorno
DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// CORS: los orígenes permitidos vienen de la configuración (App__Origenes)
var origenes = (builder.Configuration["App:Origenes"] ?? "http://localhost:4200")
    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

builder.Services.AddCors(o =>
    o.AddPolicy("Angular", p => p
        .WithOrigins(origenes)
        .AllowAnyHeader()
        .AllowAnyMethod()));

var cn = builder.Configuration.GetConnectionString("Restaurante");
if (string.IsNullOrWhiteSpace(cn))
    throw new InvalidOperationException("Falta la variable ConnectionStrings__Restaurante.");

builder.Services.AddDbContext<RestauranteContext>(o =>
{
    o.UseSqlServer(cn);

    if (builder.Environment.IsDevelopment())
        o.LogTo(Console.WriteLine,
                new[] { DbLoggerCategory.Database.Command.Name },
                LogLevel.Information);
});

// Capas
builder.Services.AddScoped<IMesaRepositorio, MesaRepositorio>();
builder.Services.AddScoped<MesaServicio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<UsuarioServicio>();
builder.Services.AddScoped<IPlatoRepositorio, PlatoRepositorio>();
builder.Services.AddScoped<PlatoServicio>();
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<CategoriaServicio>();
builder.Services.AddScoped<IReporteRepositorio, ReporteRepositorio>();
builder.Services.AddScoped<ReporteServicio>();
builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
builder.Services.AddScoped<PedidoServicio>();
builder.Services.AddScoped<TokenServicio>();
builder.Services.AddScoped<AuthServicio>();

var jwt = builder.Configuration.GetSection("Jwt");
var jwtKey = jwt["Key"]
    ?? throw new InvalidOperationException("Falta la variable Jwt__Key.");
var jwtKeyBytes = Encoding.UTF8.GetBytes(jwtKey);
if (jwtKeyBytes.Length < 32)
    throw new InvalidOperationException("Jwt__Key debe tener al menos 32 bytes.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
            RoleClaimType = "role",
            NameClaimType = "name",
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("SoloAdmin",
        p => p.RequireRole(Roles.Administrador))
    .AddPolicy("Personal",
        p => p.RequireRole(Roles.Administrador, Roles.Mesero, Roles.Cocina))
    .AddPolicy("Mesero",
        p => p.RequireRole(Roles.Mesero))
    .AddPolicy("Cocina",
        p => p.RequireRole(Roles.Cocina))
    .AddPolicy("MeseroOAdmin",
        p => p.RequireRole(Roles.Administrador, Roles.Mesero));

var app = builder.Build();

// NUEVO: crea las tablas y el primer administrador al arrancar
await Semilla.PrepararAsync(app);

app.UseExceptionHandler(errorApp =>
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { error = "Ocurrió un error interno en el servidor." });
    }));

app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();

app.MapPlatoEndpoints();
app.MapCategoriaEndpoints();
app.MapMesaEndpoints();
app.MapReporteEndpoints();
app.MapUsuarioEndpoints();
app.MapAuthEndpoints();
app.MapPedidoEndpoints();

app.Run();