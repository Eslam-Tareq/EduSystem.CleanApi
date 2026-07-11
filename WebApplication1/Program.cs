using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Text;
using WebApplication1.Configuration;
using WebApplication1.Extensions;
using WebApplication1.Middleware;
using WebApplication1.Models;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Configure Serilog
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                Log.Information("Starting Web Application...");
                var builder = WebApplication.CreateBuilder(args);

                // Use Serilog
                builder.Host.UseSerilog();

                // Add services to the container.
                DotNetEnv.Env.Load();
                builder.Configuration.AddEnvironmentVariables();
                var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET");
                var jwtSecurityKey = new SymmetricSecurityKey(Encoding.Latin1.GetBytes(jwtSecret));

                builder.Services.Configure<AppSettings>(op =>
                {
                    op.Jwt_Secret = jwtSecret;
                });

                builder.Services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
                    });
              
            
                // Register DbContext
                builder.Services.AddDbContext<EduDbContext>(op =>
                    op.UseSqlServer(
                        Environment.GetEnvironmentVariable("DATA_BASE_CONNECTION_STRNIG"),
                        sqlOptions => sqlOptions.EnableRetryOnFailure()
                    )
                );

                // Register ASP.NET Core Identity
                builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
                {
                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequiredLength = 3;
                })
                .AddEntityFrameworkStores<EduDbContext>()
                .AddDefaultTokenProviders();

                // Register Authentication
                builder.Services.AddAuthentication(op =>
                {
                    op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(op =>
                {
                    op.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        IssuerSigningKey = jwtSecurityKey,
                        ValidateIssuer = false
                    };
                });

                // Register Application and Infrastructure Services
                builder.Services.AddApplicationServices();

                var app = builder.Build();

                // Use Global Exception Middleware
                app.UseMiddleware<ExceptionMiddleware>();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwaggerDocs();
                }

                app.UseHttpsRedirection();
                app.UseAuthentication();
                app.UseAuthorization();

                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application start-up failed");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
