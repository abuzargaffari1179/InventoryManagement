using InventoryManagement.API.Data;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace InventoryManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var key = builder.Configuration["Jwt:Key"];

            if (string.IsNullOrEmpty(key))
                throw new Exception("JWT Key missing in appsettings.json");

            // ================= JWT AUTH =================
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(key)
                    ),

                    ClockSkew = TimeSpan.Zero // 🔥 IMPORTANT FIX
                };
            });

            // ================= CORS (FIXED SECURITY) =================
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowMvc",
                    policy =>
                    {
                        policy.WithOrigins("https://localhost:7236")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            // ================= SERVICES =================
            builder.Services.AddScoped<JwtService>();
            builder.Services.AddScoped<IAuditService, AuditService>();

            builder.Services.AddDbContext<InventoryDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                ));

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddHttpClient();

            // ================= SWAGGER JWT =================
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter: Bearer {your token}"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                        new string[] {}
                    }
                });
            });

            var app = builder.Build();

            // ================= PIPELINE =================

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts(); // 🔥 SECURITY FIX
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowMvc"); // 🔥 FIXED (NOT OPEN ANYMORE)

            app.UseAuthentication(); // 🔐 MUST
            app.UseAuthorization();  // 🔐 MUST

            app.MapControllers();

            app.Run();
        }
    }
}