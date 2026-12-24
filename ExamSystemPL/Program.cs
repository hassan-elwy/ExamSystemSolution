using ExamSystemBLL.Services.Classes;
using ExamSystemBLL.Services.Interfaces;
using ExamSystemDAL.Data.Contexts;
using ExamSystemDAL.Models.IdentityModule;
using ExamSystemDAL.Reposatory.Classes;
using ExamSystemDAL.Reposatory.interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace ExamSystemPL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ExamDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

            }
            );
            builder.Services.AddDbContext<ExamIdentityDbContext>(options =>
            {

                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));

            }
            );

            builder.Services.AddIdentityCore<Appuser>().AddEntityFrameworkStores<ExamIdentityDbContext>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
              .AddJwtBearer(options =>
              {
                  options.SaveToken = true;
                  options.IncludeErrorDetails = true;
                  options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                  {
                      ValidateIssuer = true,
                      ValidateAudience = true,
                      ValidateLifetime = true,
                      ValidIssuer = builder.Configuration["JWTOptions:Issuer"],
                      ValidAudience = builder.Configuration["JWTOptions:Audience"],
                      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:SecretKey"]))
                  };
                  options.Events = new JwtBearerEvents
                  {
                      OnMessageReceived = ctx =>
                      {
                          var header = ctx.Request.Headers["Authorization"].ToString();
                          Console.WriteLine($"[JWT] Authorization header: '{header}'");
                          return Task.CompletedTask;
                      },
                      OnAuthenticationFailed = ctx =>
                      {
                          Console.WriteLine($"[JWT] FAILED: {ctx.Exception.GetType().Name}: {ctx.Exception.Message}");
                          return Task.CompletedTask;
                      },
                      OnChallenge = ctx =>
                      {
                          Console.WriteLine($"[JWT] Challenge. Error='{ctx.Error}' Description='{ctx.ErrorDescription}'");
                          return Task.CompletedTask;
                      }
                  };
              });
            builder.Services.AddAuthorization(o =>
            {
                o.AddPolicy("Adminstration", p =>
                    p.RequireClaim(ClaimTypes.Role,"Admin" ));
            });
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<IAdminService, AdminService>();
            builder.Services.AddScoped<IStudentServices,StudentServices>(); 
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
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
                    Description = "Paste the token only, without the word Bearer."
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
            });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();


            app.UseCors("AllowAngular");
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
