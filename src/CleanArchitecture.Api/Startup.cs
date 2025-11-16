using AspNetCoreRateLimit;
using CleanArchitecture.Api.Middleware;
using CleanArchitecture.Api.Options;
using CleanArchitecture.Application.Features.Materials.Commands.CreateProduct;
using CleanArchitecture.Application.Features.Patients.Commands.CreatePatients;
using CleanArchitecture.Application.Features.Patients.Validators;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Application.Mapping;
using CleanArchitecture.Application.Pipeline;
using CleanArchitecture.Infrastructure.Data;
using CleanArchitecture.Infrastructure.Repositories.Auth;
using CleanArchitecture.Infrastructure.Repositories.Materials;
using CleanArchitecture.Infrastructure.Repositories.Patients;
using CleanArchitecture.Infrastructure.Security;
using CleanArchitecture.Infrastructure.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using System.Text;

public sealed class Startup
{
    public IConfiguration Configuration { get; }
    public Startup(IConfiguration configuration) => Configuration = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);

        services.AddApiVersioning(opt =>
        {
            opt.DefaultApiVersion = new ApiVersion(1, 0);
            opt.AssumeDefaultVersionWhenUnspecified = true;
            opt.ReportApiVersions = true;
        });
        services.AddVersionedApiExplorer(opt =>
        {
            opt.GroupNameFormat = "'v'VVV";
            opt.SubstituteApiVersionInUrl = true;
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Clinica API", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme{ Description="JWT Bearer. Ej: Bearer {token}", Name="Authorization", In=ParameterLocation.Header, Type=SecuritySchemeType.Http, Scheme="bearer" });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement{ { new OpenApiSecurityScheme{ Reference = new OpenApiReference{ Type=ReferenceType.SecurityScheme, Id="Bearer"} }, Array.Empty<string>() } });
        });

        var cors = Configuration.GetSection("Cors").Get<CorsSettings>() ?? new CorsSettings();

        services.AddCors(opt =>
        {
            opt.AddPolicy("Default", builder =>
            {
                var origins = (cors.AllowedOrigins ?? Array.Empty<string>())
                              .Where(o => !string.IsNullOrWhiteSpace(o))
                              .Distinct(StringComparer.OrdinalIgnoreCase)
                              .ToArray();

                if (origins.Length > 0)
                {
                    builder.WithOrigins(origins)
                           .AllowAnyHeader()
                           .AllowAnyMethod();

                    if (cors.AllowCredentials)
                        builder.AllowCredentials();
                }
                else
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyHeader()
                           .AllowAnyMethod();
                }

                if (cors.ExposedHeaders?.Length > 0)
                    builder.WithExposedHeaders(cors.ExposedHeaders);

                builder.SetPreflightMaxAge(TimeSpan.FromHours(Math.Max(0, cors.PreflightMaxAgeHours)));
            });
        });

        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddMediatR(typeof(CreatePatientCommand).Assembly, typeof(CreateProductCommand).Assembly);
        services.AddValidatorsFromAssemblyContaining<CreatePatientValidator>();
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        services.AddSingleton<IDbConnectionFactory>(sp => new SqlConnectionFactory(Configuration.GetConnectionString("SqlServer")!));
        services.AddScoped<IProductRepository, MaterialRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditRepository, AuditRepository>();

        var jwt = Configuration.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwt["Key"]!);
        services.AddAuthentication(o => { o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; })
            .AddJwtBearer(o => { o.RequireHttpsMetadata=true; o.SaveToken=true; o.TokenValidationParameters = new TokenValidationParameters{ ValidateIssuer=true, ValidateAudience=true, ValidateIssuerSigningKey=true, ValidateLifetime=true, ValidIssuer=jwt["Issuer"], ValidAudience=jwt["Audience"], IssuerSigningKey = new SymmetricSecurityKey(key), ClockSkew=TimeSpan.FromSeconds(30)}; });

        services.AddAuthorization(o => o.AddPolicy("RequireAdmin", p => p.RequireRole("Admin")));

        services.AddOptions();
        services.AddMemoryCache();
        services.Configure<StorageOptions>(Configuration.GetSection("Storage"));
        services.Configure<IpRateLimitOptions>(Configuration.GetSection("IpRateLimiting"));
        services.Configure<IpRateLimitPolicies>(Configuration.GetSection("IpRateLimitPolicies"));
        services.AddInMemoryRateLimiting();
        services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

        services.AddHttpClient("external").AddPolicyHandler(HttpPolicyExtensions.HandleTransientHttpError().WaitAndRetryAsync(3, i => TimeSpan.FromMilliseconds(200*i)));

        services.AddHealthChecks();
    }

    public void Configure(WebApplication app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        else
        {
            app.UseHttpsRedirection();
        }
        app.UseStaticFiles();

        app.UseRouting();
        app.UseCors("Default");
        app.UseIpRateLimiting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseMiddleware<AuditMiddleware>();
        app.UseMiddleware<ApiExceptionMiddleware>();

        app.MapHealthChecks("/health");
        app.MapControllers();
    }
}
