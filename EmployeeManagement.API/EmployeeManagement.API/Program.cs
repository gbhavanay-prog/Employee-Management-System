
using EmployeeManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.Middleware;
using Serilog;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using EmployeeManagement.API.Constants;
using Microsoft.AspNetCore.Identity;
using EmployeeManagement.API.Models;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);


// CONFIGURE SERILOG

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override(
            "Microsoft.AspNetCore",
            Serilog.Events.LogEventLevel.Warning
        )
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            "Logs/log-.txt",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14
        );
});


// REGISTER CONTROLLERS

builder.Services.AddControllers();


// DEPENDENCY INJECTION

builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();


// DATABASE CONFIGURATION

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


// OPENAPI CONFIGURATION WITH JWT AUTHORIZATION

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??= new OpenApiComponents();

            document.Components.SecuritySchemes ??=
                new Dictionary<string, IOpenApiSecurityScheme>();

            document.Components.SecuritySchemes["Bearer"] =
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Enter your JWT access token."
                };

            document.Security ??=
                new List<OpenApiSecurityRequirement>();

            document.Security.Add(
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer", document
                    )] = new List<string>()
                });

            return Task.CompletedTask;
        });
});


// JWT AUTHENTICATION CONFIGURATION

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT key is missing."
    );

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme
)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,

            ValidateAudience = true,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ValidIssuer =
                builder.Configuration["Jwt:Issuer"],

            ValidAudience =
                builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                ),

            ClockSkew = TimeSpan.Zero
        };
});


// ROLE-BASED AUTHORIZATION POLICIES

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireRole(UserRoles.Admin);
    });

    options.AddPolicy("AdminOrUser", policy =>
    {
        policy.RequireRole(
            UserRoles.Admin,
            UserRoles.User
        );
    });
});


// BUILD APPLICATION

var app = builder.Build();


// HTTP REQUEST LOGGING

app.UseSerilogRequestLogging();


// GLOBAL EXCEPTION HANDLING

app.UseMiddleware<ExceptionMiddleware>();


// HTTPS REDIRECTION

app.UseHttpsRedirection();


// SWAGGER CONFIGURATION

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Employee Management API v1"
        );
    });
}


// SERVE FRONTEND FILES

app.UseDefaultFiles();

app.UseStaticFiles();


// AUTHENTICATION RESPONSE SECURITY
// AND CSRF PROTECTION

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api/Auth"))
    {
        // PREVENT CACHING OF AUTHENTICATION RESPONSES

        context.Response.Headers["Cache-Control"] = "no-store";

        context.Response.Headers["Pragma"] = "no-cache";


        // VALIDATE CSRF HEADER FOR POST REQUESTS

        if (HttpMethods.IsPost(context.Request.Method))
        {
            if (!context.Request.Headers.TryGetValue(
                    "X-CSRF-Protection",
                    out var headerValue
                ) ||
                headerValue.Count != 1 ||
                headerValue[0] != "1")
            {
                context.Response.StatusCode =
                    StatusCodes.Status403Forbidden;

                await context.Response.WriteAsJsonAsync(new
                {
                    message = "CSRF validation failed."
                });

                return;
            }
        }
    }

    await next();
});


// AUTHENTICATION MIDDLEWARE

app.UseAuthentication();


// AUTHORIZATION MIDDLEWARE

app.UseAuthorization();


// MAP CONTROLLERS

app.MapControllers();


// RUN APPLICATION

app.Run();
