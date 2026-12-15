using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SistemaCuentas.Api.Aplicacion.Interfaces;
using SistemaCuentas.Api.Aplicacion.Servicios;
using SistemaCuentas.Api.Infraestructura;

namespace SistemaCuentas.Api.Configuracion;

public static class ServiciosExtensions
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection services) =>
        services
            .AddSingleton(TimeProvider.System)
            .AddScoped<IServicioCuentas, ServicioCuentas>()
            .AddScoped<IServicioTransferencias, ServicioTransferencias>();

    public static IServiceCollection AgregarInfraestructura(
        this IServiceCollection services, IConfiguration configuration)
    {
        var cadenaConexion = configuration.GetConnectionString("SistemaCuentas");
        if (string.IsNullOrWhiteSpace(cadenaConexion))
            throw new InvalidOperationException(
                "Falta la cadena de conexión. Defina la variable de entorno ConnectionStrings__SistemaCuentas.");

        return services
            .AddDbContext<ContextoCuentas>(o => o.UseSqlServer(cadenaConexion))
            .AddScoped<IRepositorioCuentas, RepositorioCuentas>()
            .AddScoped<IRepositorioTransferencias, RepositorioTransferencias>()
            .AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
    }

    public static IServiceCollection AgregarApi(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);

        // OpenAPI lee estas opciones, no las de los controladores.
        services.ConfigureHttpJsonOptions(o => o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

        return services
            .AddProblemDetails()
            .AddExceptionHandler<ManejadorExcepcionesDominio>()
            .AddOpenApi(o =>
            {
                o.AddDocumentTransformer<InformacionApiTransformer>();
                o.AddSchemaTransformer<EjemploTransferenciaTransformer>();
            });
    }
}
