using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Net.Http.Headers;
using System.Text;
using Tunewave.API.Data;
using Tunewave.API.Helpers;
using Tunewave.API.Mappings;
using Tunewave.API.Models;
using Tunewave.API.Repository;
using Tunewave.API.Repository.Implementations;
using Tunewave.API.Repository.Interfaces;
using Tunewave.API.Services.Implementations;
using Tunewave.API.Services.Interfaces;
using Microsoft.Extensions.Options;


var builder = WebApplication.CreateBuilder(args);

// ================= DATABASE =================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ================= SMTP =================
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("SmtpSettings"));
builder.Services.AddScoped<IEmailOtpService, EmailOtpService>();

// ================= AUTOMAPPER =================
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// ================= DEPENDENCY INJECTION =================
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IIntegrationService, IntegrationService>();
builder.Services.AddScoped<IFileUploadHelper, FileUploadHelper>();
builder.Services.AddScoped<ISuperAdminAuthService, SuperAdminAuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddSingleton<JwtTokenHelper>();
builder.Services.AddScoped<IInternalService, InternalService>();
builder.Services.AddScoped<IInviteFlowService, InviteFlowService>();

//builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("SmtpSettings"));

builder.Services.AddScoped<IEmailService, EmailService>();



// ================= HTTP CLIENTS =================

// ================= HTTP CLIENTS =================

// REQUIRED for IHttpClientFactory
builder.Services.AddHttpClient();

// WhatsApp
builder.Services.AddHttpClient<IWhatsAppService, WhatsAppService>();

// Zoho token service (NORMAL scoped service)
builder.Services.AddScoped<ZohoTokenService>();

// Zoho CRM / Books (Typed HttpClient)
builder.Services.AddHttpClient<ZohoCrmService>();


// ================= JWT =================
var jwtKey = builder.Configuration["JwtSettings:Secret"]
    ?? throw new Exception("JWT Secret key missing");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],

        IssuerSigningKey =
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});
/*
var jwtKey = builder.Configuration["JwtSettings:Secret"];
if (string.IsNullOrWhiteSpace(jwtKey))
    throw new Exception("JWT Secret key missing");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey =
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});*/
/*builder.Services.Configure<DiditSettings>(
    builder.Configuration.GetSection("DIDIT"));
builder.Services.AddHttpClient("DiditClient", (sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<DiditSettings>>().Value;

    client.BaseAddress = new Uri(settings.BaseUrl);  // Use sandbox URL here
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", settings.ApiKey);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});
builder.Services.AddHttpClient("DiditClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DiditSettings:BaseUrl"]);
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", builder.Configuration["DiditSettings:ApiKey"]);
});*/
/*builder.Services.AddHttpClient<DiditService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});*/
builder.Services.Configure<DiditSettings>(
    builder.Configuration.GetSection("DiditSettings"));



builder.Services.AddHttpClient();


builder.Services.AddHttpClient("DiditClient", client =>
{
    // Read BaseUrl from settings
    var baseUrl = builder.Configuration["DiditSettings:BaseUrl"];
    if (string.IsNullOrWhiteSpace(baseUrl))
        throw new Exception("Didit BaseUrl is missing in appsettings.json");

    client.BaseAddress = new Uri(baseUrl);

    // Add Authorization header (Bearer / Basic depending on DIDit)
    var apiKey = builder.Configuration["DiditSettings:ApiKey"];
    var apiSecret = builder.Configuration["DiditSettings:ApiSecret"];

    var byteArray = System.Text.Encoding.ASCII.GetBytes($"{apiKey}:{apiSecret}");
    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
});




// ================= CONTROLLERS + SWAGGER =================
builder.Services.AddControllers();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SuperAdminOnly", policy =>
        policy.RequireRole("SuperAdmin"));
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Tunewave.API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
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

// ================= CORS =================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
