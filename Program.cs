using EquityYouthApp.Data;
using EquityYouthApp.Services;
using EquityYouthApp.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Filters;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =======================
// SERILOG CONFIGURATION
// =======================
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Logger(lc => lc
        .Filter.ByExcluding(Matching.WithProperty("Message"))
        .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day))
    .CreateLogger();

builder.Host.UseSerilog();

// =================================
// CONTROLLERS + JSON + MODEL BINDER
// =================================

builder.Services.AddControllers(options =>
{
    options.ModelBinderProviders.Insert(0, new TrimmedStringModelBinderProvider());
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new TrimmedStringJsonConverter());
    options.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = true;
});

// =======================
// SWAGGER / OPENAPI
// =======================
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EquityYouthApp API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Collez uniquement le token JWT (sans 'Bearer ')"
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
                },
                Scheme = "oauth2",
                Name = "Authorization",
                In = ParameterLocation.Header
            },
            Array.Empty<string>()
        }
    });
});

// =======================
// DATABASE
// =======================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<BusinessSectorService>(); // Ajout du service d'insertion
builder.Services.Configure<NotificationSettings>(builder.Configuration.GetSection("NotificationService"));

builder.Services.AddHttpClient<NotificationService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<EntrepreneurService>();

// =======================
// CORS
// =======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// =======================
// JWT CONFIGURATION
// =======================
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

if (jwtSettings == null || string.IsNullOrEmpty(jwtSettings.SecretKey))
{
    throw new Exception("JwtSettings ou SecretKey non configuré !");
}

var keyBytes = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                var err = context.ErrorDescription ?? "Unauthorized";
                return context.Response.WriteAsync($"{{\"error\": \"Login failed\", \"details\": \"{err}\"}}");
            },
            OnForbidden = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsync("{\"error\": \"Access denied\"}");
            }
        };
    });

// =======================
// BUILD
// =======================
var app = builder.Build();

// =======================
// EXÉCUTION DU SCRIPT SQL UNE SEULE FOIS
// =======================
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Appliquer les migrations avant d'insérer les données
    await dbContext.Database.MigrateAsync();
    
    var businessSectorService = scope.ServiceProvider.GetRequiredService<BusinessSectorService>();
    
    // Appel de la méthode pour exécuter l'insertion des secteurs d'activité
    await businessSectorService.ExecuteBusinessSectorsInsertionAsync();
}

// =======================
// MIDDLEWARE PIPELINE
// =======================
app.UseSerilogRequestLogging();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/favicon-32x32.png")
    {
        context.Response.StatusCode = 204;
        return;
    }
    await next();
});

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "EquityYouthApp v1");
});

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();