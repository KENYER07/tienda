using Ecommerce.Application.Interface.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using tienda.Api.Middleware;
using tienda.Application.Interface.Repository;
using tienda.Application.Interface.Service;
using tienda.Application.Mapping;
using tienda.Application.Service;
using tienda.Domain.Entities;
using tienda.Infrastructure.Data;
using tienda.Infrastructure.Repositories;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Cargar variables de entorno desde archivo .env
DotNetEnv.Env.Load();
builder.Configuration.AddEnvironmentVariables();

// Leer las variables de entorno necesarias para la configuración
var host = Environment.GetEnvironmentVariable("HOST");
var port = Environment.GetEnvironmentVariable("PORT");
var database = Environment.GetEnvironmentVariable("DATABASE");
var user = Environment.GetEnvironmentVariable("USER");
var password = Environment.GetEnvironmentVariable("PASSWORD");
var key = Environment.GetEnvironmentVariable("JWT_KEY");
var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");


// Construir la cadena de conexión a la base de datos
var connectionString =
    $"Host={host};" +
    $"Port={port};" +
    $"Database={database};" +
    $"Username={user};" +
    $"Password={password};"+
    $"SSL Mode=Require;" +
    $"Trust Server Certificate=true;";

// Registrar el contexto de la base de datos con la cadena de conexión
builder.Services.AddDbContext<ApplicationDbContex>(options =>
    options.UseNpgsql(connectionString));


//  Definir reglas de seguridad 
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>( options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContex>()
    .AddDefaultTokenProviders();


// Registrar Repositorios con sus interfase 
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();


// Registrar Servicios con sus interface
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IVentaService, VentaService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IAuthService, AuthService>();

//configurar la autenticacion
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })

    .AddJwtBearer(options =>
    {
        options.SaveToken = true;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.ASCII.GetBytes(key!)),

                ValidateIssuer = true,

                ValidateAudience = true,

                RoleClaimType = ClaimTypes.Role,

                ValidIssuer = issuer,

                ValidAudience = audience
            };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();

                context.Response.StatusCode =
                    StatusCodes.Status401Unauthorized;

                context.Response.ContentType =
                    "application/json";

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(new
                    {
                        status = 401,
                        detail =
                            "No autenticado. El token es inválido o no fue enviado."
                    }));
            },

            OnForbidden = async context =>
            {
                context.Response.StatusCode =
                    StatusCodes.Status403Forbidden;

                context.Response.ContentType =
                    "application/json";

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(new
                    {
                        status = 403,
                        detail =
                            "Acceso denegado. No tiene permisos para acceder a este recurso."
                    }));
            }
        };
    });


// Registrar AutoMapper
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);


// Controllers
builder.Services.AddControllers();




// Swagger / OpenAPI configuration
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Version = "v1",

            Title = "Tienda API",

            Description =
                """
                API para la gestión de productos,
                ventas y usuarios.

                Incluye autenticación JWT,
                control de stock y ventas.
                """,

            Contact = new OpenApiContact
            {
                Name = "Kenyer Castillo"
            }
        });

    // Configuración JWT en Swagger
    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "Bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description =
                """
                Ingrese el token JWT.

                Ejemplo:
                Bearer eyJhbGciOi...
                """
        });
    // 2. Aplicar el esquema de seguridad a toso los endpoint protegidos de la API
    options.AddSecurityRequirement(
     new OpenApiSecurityRequirement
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
// Configuración de CORS
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.WithOrigins(
                "http://localhost:4200",    // Angular
                "http://localhost:3000"    // React
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
        }
        else
        {
            // Solo para desarrollo si no hay configuración
            policy.AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});
//construir la aplicacion
var app = builder.Build();


// Registrar el middleware de manejo de excepciones
app.UseMiddleware<ExceptionMiddleware>();


// Configuracion para entornos de desarollo y producion.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "tienda API v1");
});


app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger/index.html");
    return Task.CompletedTask;
});


app.UseCors("FrontendPolicy");


// Soporte para la autenticacion
app.UseAuthentication();
app.UseAuthorization();

//mapear controladores
app.MapControllers();
if (app.Environment.IsDevelopment())
{
    app.Run();
}
else
{
    var apiPort = Environment.GetEnvironmentVariable("PORT") ?? "8080";
    app.Run($"http://0.0.0.0:{apiPort}");
}
