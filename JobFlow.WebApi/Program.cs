using System.Text;
using JobFlow.Application;
using JobFlow.Application.DTOs;
using JobFlow.Infrastructure;
using JobFlow.Infrastructure.DbSeeder;
using JobFlow.Infrastructure.Identity;
using JobFlow.Scheduler.Quartz;
using JobFlow.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration).AddJwtConfiguration(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddJobFlowScheduling(builder.Configuration);

// Controllers + model-validation errors in ApiResponse format (400)
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .ToDictionary(
                e => e.Key,
                e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray());

        return new BadRequestObjectResult(
            ApiResponse.Fail(400, "Validation failed", errors));
    };
});

// JWT authentication
var jwt = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
          ?? throw new InvalidOperationException("Jwt configuration section is missing");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false; // keep "sub", "role", "name" as issued
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
            RoleClaimType = "role",
            NameClaimType = "name",
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var header = context.Request.Headers.Authorization.ToString();
                Console.WriteLine($"[JWT] MessageReceived. Authorization header: " +
                                  (string.IsNullOrEmpty(header) ? "MISSING" : $"present ({header.Length} chars)"));
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"[JWT] FAILED: {context.Exception.GetType().Name}: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine($"[JWT] VALIDATED for sub={context.Principal?.FindFirst("sub")?.Value}");
                return Task.CompletedTask;
            },
            // 401: missing, invalid or expired token
            OnChallenge = async context =>
            {
                Console.WriteLine($"[JWT] CHALLENGE: error={context.Error}, failure={context.AuthenticateFailure?.Message}");
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(ApiResponse.Fail(401, "Unauthorized"));
            },
            // 403: valid token, wrong role
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(ApiResponse.Fail(403, "Forbidden"));
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the JWT only (no 'Bearer ' prefix)"
    });

    c.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference("Bearer", document),
                new List<string>()
            }
        });
});

var app = builder.Build();

Console.WriteLine("=== JobFlow.WebApi BUILD CHECK v2 ===");

// Seed once (roles first, then admin)
await IdentitySeeder.SeedRolesAsync(app.Services);
await IdentitySeeder.SeedAdminAsync(app.Services, app.Configuration);

// Middleware order matters
app.UseMiddleware<GlobalExceptionMiddleware>();   // 1. exception handling

// TEMPORARY: request logger, remove once auth works
app.Use(async (ctx, next) =>
{
    Console.WriteLine($">> {ctx.Request.Method} {ctx.Request.Scheme}://{ctx.Request.Host}{ctx.Request.Path}");
    await next();
    Console.WriteLine($"<< {ctx.Response.StatusCode}");
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();                        
app.UseAuthentication();                          
app.UseAuthorization();                           
app.MapControllers();                             

app.MapGet("/", () => "JobFlow.WebApi is running....");

await IdentitySeeder.SeedRolesAsync(app.Services);
await IdentitySeeder.SeedAdminAsync(app.Services, app.Configuration);

app.Run();
