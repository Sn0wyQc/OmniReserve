using System.Text;
using System.Threading.RateLimiting;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OmniReserve.Application;
using OmniReserve.Infrastructure;
using OmniReserve.Infrastructure.Persistence;
using OmniReserve.Infrastructure.Security;
using Serilog;
using Serilog.Formatting.Compact;

// 1. Inicialización Temprana ("Two-stage initialization")
Log.Logger = new LoggerConfiguration()
    // Configuramos Serilog para usar el formateador JSON Compacto en la salida estándar
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .CreateLogger();

try
{
    Log.Information("Iniciando la aplicación web OmniReserve...");

    var builder = WebApplication.CreateBuilder(args);

    // 2. Reemplazar el logger interno de ASP.NET Core con nuestra instancia de Serilog
    builder.Host.UseSerilog();

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // 1. Obtener las cadenas de conexión (definidas en los Días 10 y 20)
    var pgConnectionString = builder.Configuration.GetConnectionString("OmniReserveDb");
    var redisConnectionString = builder.Configuration.GetConnectionString("RedisConnection");

    // Redis (cache distribuida). Debe registrarse ANTES de builder.Build().
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnectionString;
    });

    // 2. Configurar el pipeline de Health Checks
    builder.Services.AddHealthChecks()
        .AddNpgSql(
            connectionString: pgConnectionString!,
            name: "OmniReserve_Postgres",
            tags: new[] { "database", "sql" });
            
    // Rate limiting (también ANTES de builder.Build())
    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        options.AddFixedWindowLimiter("GlobalLimit", opt =>
        {
            opt.PermitLimit = 100;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueLimit = 0;
        });

        options.AddFixedWindowLimiter("AuthLimit", opt =>
        {
            opt.PermitLimit = 3; // Límite brutal: 3 intentos
            opt.Window = TimeSpan.FromSeconds(30); // Cada 30 segundos
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = 0; // Rechazo absoluto inmediato
        });
    });

    var jwtSettingsSection = builder.Configuration.GetSection(JwtSettings.SectionName);
    var secret = jwtSettingsSection["Secret"];
    var issuer = jwtSettingsSection["Issuer"];
    var audience = jwtSettingsSection["Audience"];

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!))
            };
        });

    builder.Services.AddAuthorization();

    // Swagger: una sola llamada a AddSwaggerGen con toda la configuración
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "OmniReserve API",
            Version = "v1",
            Description = "API del Hotel OmniReserve para la gestión de habitaciones y reservas."
        });

        var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath);
        }

        // 1. Definición de seguridad (el botón "Authorize" en la UI)
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Ingrese \"Bearer\" [espacio] y luego su token válido.\r\n\r\nEjemplo: \"Bearer eyJhbGciOiJIUzI1Ni...\""
        });

        // 2. Requisito aplicado globalmente (Swashbuckle 10 / Microsoft.OpenApi 2.x)
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
    });

    var app = builder.Build();

    // 3. Opcional pero recomendado: Registrar las peticiones HTTP
    app.UseSerilogRequestLogging();

    // Aplica las migraciones pendientes al arrancar (necesario con Docker: la BD empieza vacía).
    // Solo con proveedor relacional: los tests de integración usan InMemory, que no admite Migrate().
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (db.Database.IsRelational())
        {
            db.Database.Migrate();
        }
    }

    app.UseMiddleware<OmniReserve.Api.Middlewares.GlobalExceptionHandlingMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseRouting();

    app.UseRateLimiter();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    // 3. Mapear el endpoint de salida JSON
    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        // Reemplaza la salida de texto plano con un documento JSON detallado
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    app.Run();
}
catch (Exception ex)
{
    // Captura crasheos críticos durante el arranque (Ej. puerto ocupado, error de inyección)
    Log.Fatal(ex, "Terminación inesperada del host de la aplicación.");
}
finally
{
    // Asegurar que cualquier log en memoria se escriba antes de que el proceso muera
    Log.CloseAndFlush();
}

public partial class Program { }