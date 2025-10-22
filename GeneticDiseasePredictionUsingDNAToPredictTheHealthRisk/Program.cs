
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IRepositories;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Interfaces.IService;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Services;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Settings;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.AppDbContext;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connecttionString = builder.Configuration.GetConnectionString("DefaultConnection");
            //var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSetting>();
            // Add services to the container.
            //Repositories
            builder.Services.AddScoped<ICurrentUser, CurrentUser>();
            builder.Services.AddScoped<IDNASequenceRepository, DNASequenceRepository>();
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //Services
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IDNAPredictionService, DNAPredictionService>();
            builder.Services.AddScoped<IJwtSettingService, JwtSettingService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.Configure<JwtSetting>(builder.Configuration.GetSection("JwtSettings"));

            builder.Services.AddDbContext<DbAppContext>(option => option.UseMySQL(connecttionString));
            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
             .AddJwtBearer(option =>
             {
                 var jwtSettings = builder.Services.BuildServiceProvider()
                                       .GetRequiredService<IOptions<JwtSetting>>().Value;
                 option.TokenValidationParameters = new TokenValidationParameters
                 {
                     ValidateIssuer = true,
                     ValidateAudience = true,
                     ValidateLifetime = true,
                     ValidateIssuerSigningKey = true,
                     ValidIssuer = jwtSettings.Issuer,
                     ValidAudience = jwtSettings.Audience,
                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
                 };
             });

            //Swagger Service
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1",
                    new()
                    {
                        Title = "GENETIC DISEASE PREDICTION: USING DNA DATA TO PREDICT HEALTH RISKS",
                        Version = "v1",
                        Contact = new()
                        {
                            Name = "E-mail",
                            Email = "raphael.com"
                        }
                    });

                c.AddSecurityRequirement(new()
           {
                {
                    new()
                    {
                        Reference = new()
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                    },
                    new List<string>()
                }
           });

                // Configure Swagger to use JWT Bearer token authentication
                c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
                {
                    Description = "Input your Bearer token to access this API",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT"
                });



                c.MapType<IFormFile>(() => new OpenApiSchema { Type = "string", Format = "binary" });
            });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
