using System.Text;
using System.Diagnostics;
using HelpdeskIT.Api.Data;
using HelpdeskIT.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add controllers and services
builder.Services.AddControllers()
  .AddJsonOptions(options => {
    options.JsonSerializerOptions.ReferenceHandler =
      System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.PropertyNamingPolicy =
      System.Text.Json.JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.Converters.Add(
      new System.Text.Json.Serialization.JsonStringEnumConverter());
  });

builder.Services.AddScoped<HelpdeskIT.Api.Services.AssetHistoryService>();
builder.Services.AddScoped<HelpdeskIT.Api.Interfaces.IAuthService, HelpdeskIT.Api.Services.AuthService>();
builder.Services.AddScoped<HelpdeskIT.Api.Interfaces.IUserService, HelpdeskIT.Api.Services.UserService>();
builder.Services.AddScoped<HelpdeskIT.Api.Interfaces.ILocationService, HelpdeskIT.Api.Services.LocationService>();
builder.Services.AddScoped<HelpdeskIT.Api.Interfaces.IAssetService, HelpdeskIT.Api.Services.AssetService>();
builder.Services.AddScoped<HelpdeskIT.Api.Interfaces.ITicketService, HelpdeskIT.Api.Services.TicketService>();

// Configure Database and Enums
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString)) {
  throw new InvalidOperationException(
    "ConnectionStrings:DefaultConnection is missing. " +
    "Set it with 'dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"Host=...;Database=...;Username=...;Password=...\"'.");
}

var translator = new Npgsql.NameTranslation.NpgsqlNullNameTranslator();
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.MapEnum<Role>("Role", translator);
dataSourceBuilder.MapEnum<AssetStatus>("AssetStatus", translator);
dataSourceBuilder.MapEnum<TicketStatus>("TicketStatus", translator);
dataSourceBuilder.MapEnum<TicketPriority>("TicketPriority", translator);
dataSourceBuilder.MapEnum<EntityType>("EntityType", translator);
dataSourceBuilder.MapEnum<PeripheralType>("PeripheralType", translator);
dataSourceBuilder.MapEnum<NetworkDeviceType>("NetworkDeviceType", translator);
var dataSource = dataSourceBuilder.Build();

builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseNpgsql(dataSource, npgsqlOptions => {
    npgsqlOptions.MapEnum<Role>("Role", null, translator);
    npgsqlOptions.MapEnum<AssetStatus>("AssetStatus", null, translator);
    npgsqlOptions.MapEnum<TicketStatus>("TicketStatus", null, translator);
    npgsqlOptions.MapEnum<TicketPriority>("TicketPriority", null, translator);
    npgsqlOptions.MapEnum<EntityType>("EntityType", null, translator);
    npgsqlOptions.MapEnum<PeripheralType>("PeripheralType", null, translator);
    npgsqlOptions.MapEnum<NetworkDeviceType>("NetworkDeviceType", null, translator);
  }));

// Configure JWT Authentication
var jwtSecret = builder.Configuration["JwtSettings:Secret"];
if (string.IsNullOrWhiteSpace(jwtSecret)) {
  throw new InvalidOperationException(
    "JwtSettings:Secret is missing. " +
    "Set it with 'dotnet user-secrets set \"JwtSettings:Secret\" \"your-very-long-secret-key\"'.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
      ValidateIssuerSigningKey = true,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
      ValidateIssuer = false,
      ValidateAudience = false,
      ClockSkew = TimeSpan.Zero
    };
    options.Events = new JwtBearerEvents {
      OnMessageReceived = context => {
        if (string.IsNullOrEmpty(context.Token)) {
          context.Token = context.Request.Cookies["accessToken"];
        }
        return Task.CompletedTask;
      }
    };
  });

var allowedCorsOrigins = builder.Configuration
  .GetSection("Cors:AllowedOrigins")
  .Get<string[]>();

if (allowedCorsOrigins is null || allowedCorsOrigins.Length == 0) {
  allowedCorsOrigins = new[] {
    "http://localhost:3000",
    "https://localhost:3000",
    "http://localhost:5173",
    "https://localhost:5173"
  };
}

builder.Services.AddCors(options => {
  options.AddPolicy("FrontendCors", policy =>
    policy.WithOrigins(allowedCorsOrigins)
      .AllowAnyMethod()
      .AllowAnyHeader()
      .AllowCredentials());
});

builder.Services.AddRouting(options => {
  options.LowercaseUrls = true;

  options.LowercaseQueryStrings = true;
});

builder.Services.AddAuthorization();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
  app.MapOpenApi();
  app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.Use(async (context, next) => {
  var stopwatch = Stopwatch.StartNew();
  var request = context.Request;

  app.Logger.LogInformation(
    "Request started: {Method} {Path}{QueryString}",
    request.Method,
    request.Path,
    request.QueryString);

  await next();

  stopwatch.Stop();
  app.Logger.LogInformation(
    "Request finished: {Method} {Path} responded {StatusCode} in {ElapsedMs}ms",
    request.Method,
    request.Path,
    context.Response.StatusCode,
    stopwatch.ElapsedMilliseconds);
});

app.UseCors("FrontendCors");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
