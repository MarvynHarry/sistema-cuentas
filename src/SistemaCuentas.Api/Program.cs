using SistemaCuentas.Api.Configuracion;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AgregarAplicacion()
    .AgregarInfraestructura(builder.Configuration)
    .AgregarApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/openapi/v1.json", "Sistema de cuentas");
    o.DocumentTitle = "Sistema de cuentas";
    o.EnableTryItOutByDefault();
});
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.MapControllers();

app.Run();
