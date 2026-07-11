using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using System;
using System.Collections.Generic;
using System.IO;
using WebApplication1.Mapping;
using WebApplication1.Repositories;
using WebApplication1.Services;
using WebApplication1.Validation;

namespace WebApplication1.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Business Services
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IInstructorService, InstructorService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<ITopicService, TopicService>();
            services.AddScoped<IAuthService, AuthService>();

            // AutoMapper
            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

            // FluentValidation
            services.AddValidatorsFromAssemblyContaining<RegisterStudentRequestValidator>();
            services.AddFluentValidationAutoValidation();

            // Add Swagger Services
            services.AddSwaggerServices();

            // Add Cors Services
            services.AddCorsServices();

            return services;
        }

        private static IServiceCollection AddCorsServices(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            return services;
        }

        private static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                var xmlFiles = new[]
                {
                    "WebApplication1.xml"
                };

                foreach (var xmlFile in xmlFiles)
                {
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                    if (File.Exists(xmlPath))
                    {
                        options.IncludeXmlComments(xmlPath);
                    }
                }

                options.SwaggerDoc("v1",
                    new OpenApiInfo
                    {
                        Title = "Education System API",
                        Version = "v1",
                        Contact = new OpenApiContact
                        {
                            Name = "Education System API Support",
                            Email = "support@education.com"
                        }
                    });

                options.AddSecurityDefinition("bearer",
                    new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Description = "JWT Authorization header using the Bearer scheme."
                    });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                    { [new OpenApiSecuritySchemeReference("bearer", document)] = [] });
            });

            return services;
        }
    }
}
