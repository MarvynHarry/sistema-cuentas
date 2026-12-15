using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace SistemaCuentas.Api.Configuracion;

public class InformacionApiTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Sistema de cuentas",
            Version = "v1",
            Description = "Consulta de cuentas, transacciones y transferencias."
        };
        return Task.CompletedTask;
    }
}
