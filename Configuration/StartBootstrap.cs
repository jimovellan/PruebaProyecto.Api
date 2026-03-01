namespace PruebaProyecto.Api.Configuration;

/// <summary>
/// Clase encargada de la configuración inicial de la aplicación (Bootstrap).
/// Centraliza las configuraciones de servicios, middleware y Swagger.
/// </summary>
public static class StartBootstrap
{
    /// <summary>
    /// Configura los servicios de la aplicación.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Agregar servicios de controladores
        services.AddControllers();

        // Agregar Swagger
        AddSwaggerConfiguration(services, configuration);

        // Agregar CORS si es necesario
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll",
                builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
        });

        return services;
    }

    /// <summary>
    /// Configura los middleware de la aplicación.
    /// </summary>
    public static WebApplication UseApplicationMiddleware(this WebApplication app, IConfiguration configuration)
    {
        // Configurar Swagger en desarrollo
        if (app.Environment.IsDevelopment())
        {
            var apiPath = configuration["ApiSettings:Path"] ?? string.Empty;
            var swaggerRoutePrefix = string.IsNullOrEmpty(apiPath)
                ? "swagger"
                : $"{apiPath}/swagger";

            app.UseSwagger(options =>
            {
                options.RouteTemplate = swaggerRoutePrefix + "/{documentName}/swagger.json";
            });

            app.UseSwaggerUI(options =>
            {
                options.RoutePrefix = swaggerRoutePrefix;
                options.SwaggerEndpoint("./v1/swagger.json", "PruebaProyecto API v1");
            });
        }

        app.UseHttpsRedirection();

        app.UseCors("AllowAll");

        app.UseAuthorization();

        app.MapControllers();

        return app;
    }

    /// <summary>
    /// Configura Swagger para la documentación de la API.
    /// </summary>
    private static void AddSwaggerConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "PruebaProyecto API",
                Version = "v1",
                Description = "API de PruebaProyecto - Clean Architecture con .NET 10"
            });

            // Agregue la documentación XML si es necesario
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });
    }
}
