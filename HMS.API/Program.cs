using Asp.Versioning;
using AutoMapper.Internal;
using Azure.Storage.Blobs;
using FluentValidation;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Repository.Pattern.UnitOfWork;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.Globalization;
using System.Text;
using HMS.Data.ApplicationContext;
using HMS.Entities.Identity;
using HMS.Models.AppSettingsOptions;

using HMS.Repository.Repository;
using HMS.Services.Auth;

using HMS.Services.Filters;
using HMS.Services.AppFileHandler;
using HMS.Services.Jwt;
using HMS.Services.Mapper;
using HMS.Services.Middlewares;


using HMS.Services.Seeding;
using HMS.Services.Services;
using HMS.Services.Validators;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();



// =======================
// DB CONTEXT
// =======================

builder.Services.AddDbContext<HMSDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default"),
        sqlOptions =>
        {
            sqlOptions.UseNetTopologySuite();

            sqlOptions.MigrationsAssembly("HMS.Data");

            sqlOptions.CommandTimeout(180);

            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }
    ));

// =======================
// IDENTITY
// =======================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<HMSDbContext>()
    .AddDefaultTokenProviders();



// =======================
// JWT AUTH (FIX REDIRECT LOOP)
// =======================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.MapInboundClaims = false;

    var jwtSettings = builder.Configuration
        .GetSection("JwtSettings")
        .Get<JwtSettings>();

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings!.Issuer,
        ValidAudience = jwtSettings.Audience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.Key)
        ),

        RoleClaimType = "role",
        NameClaimType = "sub"
    };
});


// =======================
// API VERSIONING
// =======================
var settings = builder.Configuration
    .GetSection("ApplicationSettings")
    .Get<ApplicationSettings>()!;

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(settings.AppVersion, settings.AppSubVersion);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;

    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});



// =======================
// CUSTOM AUTHORIZATION (PERMISSIONS)
// =======================
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();




// =======================
// SERVICES / REPOSITORY
// =======================


builder.Services.AddScoped<IAppFileService, AppFileService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<SeedingDefaultRoles>();
builder.Services.AddScoped<SeedingDefaultUsers>();
builder.Services.AddScoped<PermissionGenerator>();


builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<JwtService>();
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<ApplicationSettings>(
    builder.Configuration.GetSection("ApplicationSettings"));
builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration
        .GetSection("AzureBlob")["ConnectionString"];

    var options = new BlobClientOptions
    {
        Retry =
        {
            NetworkTimeout = TimeSpan.FromSeconds(60)
        }
    };

    return new BlobServiceClient(connectionString, options);
});
// =======================
// AUTOMAPPER
// =======================
builder.Services.AddAutoMapper(cfg =>
{
    cfg.Internal().MethodMappingEnabled = false;
},
typeof(UserAppProfile).Assembly);

builder.Services.AddMemoryCache();




// =======================
// CONTROLLERS
// =======================
builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssemblyContaining<CreateRoomRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://HMS-admin-dev.georgeaziz001.workers.dev"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// =======================
// HANGFIRE
// =======================
builder.Services.AddHangfire(config =>
{
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
          .UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSqlServerStorage(
    builder.Configuration.GetConnectionString("Default"),
    new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),

        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(10),

        QueuePollInterval = TimeSpan.FromSeconds(30),

        UseRecommendedIsolationLevel = true,

        DisableGlobalLocks = false,

        PrepareSchemaIfNecessary = true
    });
});
// =======================
// CORS
// =======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "https://hms-front.georgeaziz001.workers.dev"

            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});




// =======================
// APP BUILD
// =======================
var app = builder.Build();



// =======================
// LOCALIZATION
// =======================
var cultureInfo = new CultureInfo("en-US");
cultureInfo.DateTimeFormat.ShortDatePattern = "MM-dd-yyyy";
cultureInfo.DateTimeFormat.DateSeparator = "-";
var arabicCultureInfo = new CultureInfo("ar-EG");

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultureInfo),
    SupportedCultures = new[] { cultureInfo, arabicCultureInfo },
    SupportedUICultures = new[] { cultureInfo, arabicCultureInfo }
};

app.UseRequestLocalization(localizationOptions);



// =======================
// SEED DATA
// =======================


using (var scope = app.Services.CreateScope())
{
    var roleSeeder = scope.ServiceProvider.GetRequiredService<SeedingDefaultRoles>();
    var userSeeder = scope.ServiceProvider.GetRequiredService<SeedingDefaultUsers>();

    await roleSeeder.SeedAsync();
    await userSeeder.SeedEmployeeAsync();

    if (app.Environment.IsDevelopment())
    {
        await userSeeder.SeedBasicUserAsync();
        await userSeeder.SeedSuperAdminUserAsync();
        await userSeeder.SeedClaimsForAdminRole();
    }
}

// =======================
// PIPELINE
// =======================
app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("AllowFrontend");

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();



// =======================
// HANGFIRE DASHBOARD
// =======================
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});



// =======================
// ENDPOINTS
// =======================
app.MapControllers();

await app.RunAsync();
