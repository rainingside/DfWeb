namespace SleetConfig.Server.Configs.SwaggerConfig;

public static class SwaggerConfigHelper
{
    public static IServiceCollection ConfigSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options => {
            // 添加全局授权支持
            options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Name = "Authorization",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Description = "请输入 Bearer token",
                BearerFormat = "JWT",
                Scheme = "Bearer",
            });
            options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] { }
                }
            });

            //添加自定义Header
            options.OperationFilter<RequiredHeaderOperationFilter>();

            //从生成的XML文件中读取注释。
            var path = AppContext.BaseDirectory;
            var xmlFiles = Directory.GetFiles(path, "*.xml", SearchOption.TopDirectoryOnly);
            foreach (var xmlFile in xmlFiles)
            {
                options.IncludeXmlComments(xmlFile, true);
            }
        });
        return services;
    }
}
