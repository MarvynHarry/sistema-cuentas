using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using SistemaCuentas.Api.Aplicacion.Dtos;

namespace SistemaCuentas.Api.Configuracion;

public class EjemploTransferenciaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken ct)
    {
        if (context.JsonTypeInfo.Type == typeof(SolicitudTransferenciaDto))
            schema.Examples =
            [
                new JsonObject
                {
                    ["cuentaOrigen"] = "1000000001",
                    ["cuentaDestino"] = "1000000002",
                    ["monto"] = 1500.50m,
                    ["descripcion"] = "Pago de préstamo"
                }
            ];

        return Task.CompletedTask;
    }
}
