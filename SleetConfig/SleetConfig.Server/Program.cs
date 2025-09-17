using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SleetConfig.IService;
using SleetConfig.Server.Configs.JwtConfig;
using SleetConfig.Server.Configs.SwaggerConfig;
using SleetConfig.Server.Configs.SecurityConfig;
using SleetConfig.Server.Configs.JsonSerializerConfig;
using SleetConfig.Server.Middlewares;
using SleetConfig.Service;
using SleetConfig.Service.Context;
using SleetGeneral.DotNet.Middleware;
using SleetHelper.Security.Hash;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Json;
using SleetConfig.Server.Filters;
using SleetGeneral.RequestResponse;
using SleetConfig.Models.RequestResponse;

namespace SleetConfig.Server;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var config = builder.Configuration;

        // Add services to the container.
        builder.Services.AddScoped<DbContextBase>( (sp) => {
            var builder = new DbContextOptionsBuilder<MysqlDbContext>();
            builder.UseMySQL(config.GetConnectionString("SleetConfig")!);
            return new MysqlDbContext(builder.Options);
        });
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IAdminService, AdminService>();

        var jsonSerializerOptions = JsonSerializerConfigHelper.CreateDefaultJsonSerializerOptions();
        builder.Services.AddSingleton(jsonSerializerOptions);

        var securityOptions = new SecurityOptions();
        config.Bind("SecurityOptions", securityOptions);
        builder.Services.AddSingleton(securityOptions);
        builder.Services.AddSingleton<Md5HashHelper>();
        builder.Services.AddSingleton<Sha256HashHelper>();

        RrInterfaceExtensions.SetDefaultErrorCode(ResponseCodes.ServiceError);

        #region JwtBearer
        var jwtOptions = new JwtOptions();
        config.Bind("JwtOptions", jwtOptions);
        builder.Services.AddSingleton(jwtOptions);
        var jwtHelper = new JwtConfigHelper(jwtOptions);
        builder.Services.AddSingleton(jwtHelper);
        builder.Services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options => {
                options.SaveToken = jwtOptions.SaveToken;
                options.RequireHttpsMetadata = jwtOptions.RequireHttpsMetadata;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = jwtOptions.ValidateIssuer,
                    ValidateAudience = jwtOptions.ValidateAudience,
                    ValidateLifetime = jwtOptions.ValidateLifetime,
                    ValidateIssuerSigningKey = jwtOptions.ValidateIssuerSigningKey,
                    ValidIssuer = jwtOptions.ValidIssuer, // 例如： "https://localhost:5001"
                    ValidAudience = jwtOptions.ValidAudience, // 例如： "your_audience",
                    ClockSkew = new TimeSpan(0, 0, jwtOptions.ClockSkew),
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.IssuerSigningKey)),
                };
                options.Events = new JwtEventsHandler().CreateJwtBearerEvents();
            });
        #endregion

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("allow_all", policy =>
            {
                policy.AllowAnyOrigin()    // 允许任何源
                      .AllowAnyMethod()    // 允许任何方法（GET, POST, 等）
                      .AllowAnyHeader();   // 允许任何头
            });
        });

        builder.Services.AddControllers(options => {
            options.Filters.Add(typeof(MyActionFilter));
        }).AddJsonOptions(opitons => {
                opitons.JsonSerializerOptions.ConfigJsonSerializerOptions();
        });
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.ConfigSwagger();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors("allow_all");
       
        app.UseHttpsRedirection();
        app.UseMiddleware<ExceptionMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseMiddleware<VerifyMiddleware>();

        app.MapControllers();

        app.Run();
    }
}
