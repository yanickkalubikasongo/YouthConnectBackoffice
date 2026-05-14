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
using Microsoft.AspNetCore.Identity;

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

builder.Services.AddScoped<BusinessSectorService>();
builder.Services.Configure<NotificationSettings>(builder.Configuration.GetSection("NotificationService"));

builder.Services.AddHttpClient<NotificationService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<EntrepreneurService>();
builder.Services.AddScoped<IStringSanitizerService, StringSanitizerService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IClientInfoService, ClientInfoService>();
builder.Services.AddScoped<IPasswordHasher<Psi>, PasswordHasher<Psi>>();

builder.Services.AddAuthorization();   // << obligatoire pour UseAuthorization
builder.Services.AddAuthentication();  // si tu utilises l'authentification
builder.Services.AddControllers();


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

// AUTHORIZATION (SCOPES)
// =======================
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("YouthConnect", policy =>
        policy.RequireClaim("scope", "YouthConnect:YouthConnect"));

    // Authentication

    options.AddPolicy("RegisterUser", policy =>
        policy.RequireClaim("scope", "YouthConnect:AuthenticationRegister"));

    options.AddPolicy("AuthenticationView", policy =>
        policy.RequireClaim("scope", "YouthConnect:AuthenticationView"));

    // Business Sector

    options.AddPolicy("BusinessSectorsCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:BusinessSectorsCreate"));

    options.AddPolicy("BusinessSectorsView", policy =>
        policy.RequireClaim("scope", "YouthConnect:BusinessSectorsView"));

    // City

    options.AddPolicy("CitiesView", policy =>
        policy.RequireClaim("scope", "YouthConnect:CitiesView"));

    options.AddPolicy("CitiesCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:CitiesCreate"));

    // Company Type

    options.AddPolicy("CompanyTypeView", policy =>
        policy.RequireClaim("scope", "YouthConnect:CompanyTypeView"));

    options.AddPolicy("CompanyTypeCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:CompanyTypeCreate"));

    // Dashboard

    options.AddPolicy("Dashboard", policy =>
        policy.RequireClaim("scope", "YouthConnect:Dashboard"));

    // Education

    options.AddPolicy("EducationView", policy =>
        policy.RequireClaim("scope", "YouthConnect:EducationView"));

    options.AddPolicy("EducationCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:EducationCreate"));

    // Employment Status

    options.AddPolicy("EmploymentStatusView", policy =>
        policy.RequireClaim("scope", "YouthConnect:employmentStatusView"));

    options.AddPolicy("EmploymentStatusCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:employmentStatusCreate"));

    // Entrepreneur

    options.AddPolicy("EntrepreneurView", policy =>
        policy.RequireClaim("scope", "YouthConnect:EntrepreneurView"));

    options.AddPolicy("EntrepreneurCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:EntrepreneurCreate"));

    // Entrepreneur Status

    options.AddPolicy("EntrepreneurStatusCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:EntrepreneurStatusCreate"));

    options.AddPolicy("EntrepreneurStatusView", policy =>
        policy.RequireClaim("scope", "YouthConnect:EntrepreneurStatusView"));

    // Entrepreneur Training Session

    options.AddPolicy("EntrepreneurTrainingSessionCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:EntrepreneurTrainingSessionCreate"));

    // Entrepreneur Workshop Session

    options.AddPolicy("EntrepreneurWorkshopSessionCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:EntrepreneurWorkshopSessionCreate"));

    // Marital Status

    options.AddPolicy("MaritalStatusCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:MaritalStatusCreate"));

    options.AddPolicy("MaritalStatusView", policy =>
        policy.RequireClaim("scope", "YouthConnect:MaritalStatusView"));

    // Nationality

    options.AddPolicy("NationalityCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:NationalityStatusCreate"));

    options.AddPolicy("NationalityView", policy =>
        policy.RequireClaim("scope", "YouthConnect:NationalityStatusView"));

    // Project Status

    options.AddPolicy("ProjectStatusCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:ProjectStatusCreate"));

    options.AddPolicy("ProjectStatusView", policy =>
        policy.RequireClaim("scope", "YouthConnect:ProjectStatusView"));

    // Province

    options.AddPolicy("ProvinceCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:ProvinceCreate"));

    options.AddPolicy("ProvinceView", policy =>
        policy.RequireClaim("scope", "YouthConnect:ProvinceView"));

    // Trainer

    options.AddPolicy("TrainerCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainerCreate"));

    options.AddPolicy("TrainerView", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainerView"));

    options.AddPolicy("TrainerUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainerUpdate"));

    // Training Modes

    options.AddPolicy("TrainingModesCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingModesCreate"));

    options.AddPolicy("TrainingModesView", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingModesView"));

     // Training Module

    options.AddPolicy("TrainingModuleCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingModuleCreate"));

    options.AddPolicy("TrainingModuleView", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingModuleView"));

    options.AddPolicy("TrainingModuleUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingModuleUpdate"));

    // Training Session Attendance

    options.AddPolicy("TrainingSessionAttendanceCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingSessionAttendanceCreate"));

    options.AddPolicy("TrainingSessionAttendanceView", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingSessionAttendanceView"));

    options.AddPolicy("TrainingSessionAttendanceUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingSessionAttendanceUpdate"));

    // Training Sessions

    options.AddPolicy("TrainingSessionsCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingSessionsCreate"));

    options.AddPolicy("TrainingSessionsView", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingSessionsView"));

    options.AddPolicy("TrainingSessionsUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingSessionsUpdate"));

    // Training Status

    options.AddPolicy("TrainingStatusCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingStatusCreate"));

    options.AddPolicy("TrainingStatusView", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingStatusView"));

    options.AddPolicy("TrainingStatusUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:TrainingStatusUpdate"));

    // Workshop

    options.AddPolicy("WorkshopCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopCreate"));

    options.AddPolicy("WorkshopView", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopView"));

    options.AddPolicy("WorkshopUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopUpdate"));

    // Workshop Attendance

    options.AddPolicy("WorkshopAttendanceCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopAttendanceCreate"));

    options.AddPolicy("WorkshopAttendanceView", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopAttendanceView"));

    // Workshop Modes

    options.AddPolicy("WorkshopModesCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopModesCreate"));

    options.AddPolicy("WorkshopModesView", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopModesView"));

    // Workshop Sessions

    options.AddPolicy("WorkshopSessionsCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopSessionsCreate"));

    options.AddPolicy("WorkshopSessionsView", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopSessionsView"));

    options.AddPolicy("WorkshopSessionsUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopSessionsUpdate"));

    // Workshop Status

    options.AddPolicy("WorkshopStatusCreate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopStatusCreate"));

    options.AddPolicy("WorkshopStatusView", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopStatusView"));

    options.AddPolicy("WorkshopStatusUpdate", policy =>
        policy.RequireClaim("scope", "YouthConnect:WorkshopStatusUpdate"));
});

// =======================
// BUILD
// =======================
var app = builder.Build();

// ======================================
// EXÉCUTION DU SCRIPT SQL UNE SEULE FOIS
// ======================================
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