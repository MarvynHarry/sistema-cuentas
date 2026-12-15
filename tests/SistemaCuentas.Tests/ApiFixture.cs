using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

namespace SistemaCuentas.Tests;

public class ApiFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
    private WebApplicationFactory<Program>? _api;

    public string CadenaConexion { get; private set; } = "";

    public HttpClient CrearCliente() => _api!.CreateClient();

    public async Task InitializeAsync()
    {
        await _sql.StartAsync();
        await RestablecerDatosAsync();

        CadenaConexion = new SqlConnectionStringBuilder(_sql.GetConnectionString())
        {
            InitialCatalog = "SistemaCuentas"
        }.ConnectionString;

        _api = new WebApplicationFactory<Program>().WithWebHostBuilder(
            b => b.UseSetting("ConnectionStrings:SistemaCuentas", CadenaConexion));
    }

    public async Task RestablecerDatosAsync()
    {
        foreach (var archivo in new[] { "01-esquema.sql", "02-datos-prueba.sql" })
        {
            var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "database", archivo));
            var resultado = await _sql.ExecScriptAsync(script);
            Assert.True(resultado.ExitCode == 0, $"{archivo}: {resultado.Stdout} {resultado.Stderr}");
        }
    }

    public async Task DisposeAsync()
    {
        if (_api is not null)
            await _api.DisposeAsync();
        await _sql.DisposeAsync();
    }
}
