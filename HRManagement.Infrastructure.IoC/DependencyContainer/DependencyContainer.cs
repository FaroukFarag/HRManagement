using FluentValidation;
using HRManagement.Application.AutoMapper.Abstraction;
using HRManagement.Application.AutoMapper.Employees;
using HRManagement.Application.AutoMapper.Roles;
using HRManagement.Application.AutoMapper.Shared;
using HRManagement.Application.AutoMapper.Users;
using HRManagement.Application.Configurations;
using HRManagement.Application.Factories.Implementations.Employees;
using HRManagement.Application.Factories.Interfaces.Employees;
using HRManagement.Application.Interfaces.Abstraction;
using HRManagement.Application.Interfaces.Employees;
using HRManagement.Application.Interfaces.Roles;
using HRManagement.Application.Interfaces.Shared;
using HRManagement.Application.Interfaces.Users;
using HRManagement.Application.Services.Abstraction;
using HRManagement.Application.Services.Employees;
using HRManagement.Application.Services.Roles;
using HRManagement.Application.Services.Shared;
using HRManagement.Application.Services.Users;
using HRManagement.Application.Strategies.Employees;
using HRManagement.Application.Validators.Employees;
using HRManagement.Application.Validators.Roles;
using HRManagement.Application.Validators.Users;
using HRManagement.Common.Tokens.Configurations;
using HRManagement.Common.Tokens.Interfaces;
using HRManagement.Common.Tokens.Services;
using HRManagement.Domain.Constants;
using HRManagement.Domain.Interfaces.Repositories.Abstraction;
using HRManagement.Domain.Interfaces.Repositories.Employees;
using HRManagement.Domain.Interfaces.Repositories.Roles;
using HRManagement.Domain.Interfaces.Repositories.Users;
using HRManagement.Domain.Interfaces.Specifications.Absraction;
using HRManagement.Domain.Interfaces.Strategies.Employees;
using HRManagement.Domain.Interfaces.UnitOfWork;
using HRManagement.Domain.Models.Roles;
using HRManagement.Domain.Models.Users;
using HRManagement.Domain.Specifications.Absraction;
using HRManagement.Infrastructure.Data.Context;
using HRManagement.Infrastructure.Data.Repositories.Abstraction;
using HRManagement.Infrastructure.Data.Repositories.Employees;
using HRManagement.Infrastructure.Data.Repositories.Roles;
using HRManagement.Infrastructure.Data.Repositories.Users;
using HRManagement.Infrastructure.Data.Strategies.Employees;
using HRManagement.Infrastructure.Data.UnitOfWork;
using HRManagement.WebApi.Middlewares.Exceptions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace HRManagement.Infrastructure.IoC.DependencyContainer;

public static class DependencyContainer
{
    public static void RegisterConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtTokenSettings>(configuration.GetSection(JwtTokenSettings.SectionName));

        services.Configure<ImageSettings>(configuration.GetSection(ImageSettings.SectionName));
    }

    public static void RegisterServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IBaseService<,,,,,>), typeof(BaseService<,,,,,>))
            .AddScoped<ITokensService, TokensService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<IRoleService, RoleService>()
            .AddScoped<IEmployeeService, EmployeeService>()
            .AddScoped<IImageService, ImageService>();
    }

    public static void RegisterDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HRManagementDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
    }

    public static void RegisterRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IBaseRepository<,>), typeof(BaseRepository<,>))
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IRoleRepository, RoleRepository>()
            .AddScoped<ICitizenEmployeeRepository, CitizenEmployeeRepository>()
            .AddScoped<IResidentEmployeeRepository, ResidentEmployeeRepository>()
            .AddScoped<IOverseasEmployeeRepository, OverseasEmployeeRepository>()
            .AddScoped<IEmployeeRepository, EmployeeRepository>();
    }

    public static void RegisterSpecifications(this IServiceCollection services)
    {
        services.AddScoped(typeof(IBaseSpecification<>), typeof(BaseSpecification<>))
            .AddScoped(typeof(ISpecificationCombiner<>), typeof(SpecificationCombiner<>));
    }

    public static void RegisterUnitOfWork(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }

    public static IServiceCollection RegisterStrategies(this IServiceCollection services)
    {
        services.AddScoped<IResidencyStrategy, CitizenResidencyStrategy>();
        services.AddScoped<IResidencyStrategy, ResidentResidencyStrategy>();
        services.AddScoped<IResidencyStrategy, OverseasResidencyStrategy>();

        services.AddScoped<ResidencyStrategyFactory>();

        return services;
    }

    public static void RegisterFactories(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeFactory, EmployeeFactory>();
    }

    public static void RegisterAutoMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(BaseModelProfile).Assembly);
        services.AddAutoMapper(typeof(PaginatedModelProfile).Assembly);
        services.AddAutoMapper(typeof(UserProfile).Assembly);
        services.AddAutoMapper(typeof(RoleProfile).Assembly);
        services.AddAutoMapper(typeof(EmployeeProfile).Assembly);
    }

    public static void RegisterValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<UserDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<ResetPasswordDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<ForgotPasswordDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<RoleDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<EmployeeDtoValidator>();
    }

    public static void RegisterIdentity(this IServiceCollection services)
    {
        services.AddIdentity<User, Role>()
            .AddEntityFrameworkStores<HRManagementDbContext>()
            .AddDefaultTokenProviders();
    }

    public static void RegisterJwtSettings(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtTokens");
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["ValidIssuer"],
                ValidAudience = jwtSettings["ValidAudience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)),
                ClockSkew = new TimeSpan(0, 2, 0)
            };
        });
    }

    public static void RegisterCORS(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()!;

            options.AddPolicy(AppSettings.AllowedOrigins,
                policy => policy.WithOrigins(allowedOrigins)
                                .AllowAnyMethod()
                                .AllowAnyHeader()
                                .AllowCredentials());
        });
    }

    public static void ApplyMigrations(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<HRManagementDbContext>();

        dbContext.Database.Migrate();
    }

    public static void RegisterMiddlewares(this IServiceCollection services)
    {
        services.AddTransient<ExceptionHandlingMiddleware>();
    }
}
