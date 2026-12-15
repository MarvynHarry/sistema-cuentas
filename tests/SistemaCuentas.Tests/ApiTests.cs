using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace SistemaCuentas.Tests;

public class ApiTests(ApiFixture fixture) : IClassFixture<ApiFixture>, IAsyncLifetime
{
    private const string Maria = "1000000001";
    private const string Jose = "1000000002";
    private const string Dolares = "2000000001";
    private const string Inactiva = "1000000004";

    private readonly HttpClient _api = fixture.CrearCliente();

    public Task InitializeAsync() => fixture.RestablecerDatosAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Consulta_todas_las_cuentas()
    {
        var cuentas = await _api.GetFromJsonAsync<JsonElement>("/api/cuentas");

        Assert.Equal(5, cuentas.GetArrayLength());
        Assert.Equal(Maria, cuentas[0].GetProperty("numeroCuenta").GetString());
        Assert.Equal("María Pérez", cuentas[0].GetProperty("nombreCliente").GetString());
        Assert.Equal(42500m, cuentas[0].GetProperty("balance").GetDecimal());
    }

    [Fact]
    public async Task Consulta_las_transacciones_de_una_cuenta_de_la_mas_reciente_a_la_mas_antigua()
    {
        var pagina = await _api.GetFromJsonAsync<JsonElement>($"/api/cuentas/{Maria}/transacciones?tamano=2");

        Assert.Equal(3, pagina.GetProperty("total").GetInt32());
        var transacciones = pagina.GetProperty("transacciones");
        Assert.Equal(2, transacciones.GetArrayLength());
        Assert.Equal("Debito", transacciones[0].GetProperty("tipo").GetString());
        Assert.Equal(2500m, transacciones[0].GetProperty("monto").GetDecimal());
        Assert.Equal(5000m, transacciones[1].GetProperty("monto").GetDecimal());
    }

    [Theory]
    [InlineData("/api/cuentas/999/transacciones", HttpStatusCode.NotFound)]
    [InlineData($"/api/cuentas/{Maria}/transacciones?pagina=0", HttpStatusCode.BadRequest)]
    [InlineData($"/api/cuentas/{Maria}/transacciones?tamano=101", HttpStatusCode.BadRequest)]
    [InlineData($"/api/cuentas/{Maria}/transacciones?pagina=abc", HttpStatusCode.BadRequest)]
    [InlineData($"/api/cuentas/{Maria}/transacciones?pagina=2147483647", HttpStatusCode.OK)]
    public async Task Valida_la_consulta_de_transacciones(string url, HttpStatusCode esperado) =>
        Assert.Equal(esperado, (await _api.GetAsync(url)).StatusCode);

    [Fact]
    public async Task Transfiere_y_registra_el_movimiento_en_ambas_cuentas()
    {
        var respuesta = await TransferirAsync(Maria, Jose, 1000.50m);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(41499.50m, cuerpo.GetProperty("balanceOrigen").GetDecimal());

        var id = cuerpo.GetProperty("id").GetInt32();
        foreach (var (cuenta, tipo, balance) in new[] { (Maria, "Debito", 41499.50m), (Jose, "Credito", 18500.50m) })
        {
            var pagina = await _api.GetFromJsonAsync<JsonElement>($"/api/cuentas/{cuenta}/transacciones");
            var ultima = pagina.GetProperty("transacciones")[0];
            Assert.Equal(id, ultima.GetProperty("transferenciaId").GetInt32());
            Assert.Equal(tipo, ultima.GetProperty("tipo").GetString());
            Assert.Equal(balance, ultima.GetProperty("balanceResultante").GetDecimal());
        }
        await VerificarConsistenciaAsync();
    }

    [Theory]
    [InlineData(Maria, Jose, 42500.01, HttpStatusCode.UnprocessableEntity)]
    [InlineData(Maria, Dolares, 10, HttpStatusCode.UnprocessableEntity)]
    [InlineData(Maria, Inactiva, 10, HttpStatusCode.UnprocessableEntity)]
    [InlineData(Inactiva, Maria, 10, HttpStatusCode.UnprocessableEntity)]
    [InlineData(Maria, "999", 10, HttpStatusCode.NotFound)]
    [InlineData("999", Maria, 10, HttpStatusCode.NotFound)]
    [InlineData(Maria, Maria, 10, HttpStatusCode.BadRequest)]
    [InlineData(Maria, Jose, 0, HttpStatusCode.BadRequest)]
    [InlineData(Maria, Jose, -5, HttpStatusCode.BadRequest)]
    [InlineData(Maria, Jose, 1.001, HttpStatusCode.BadRequest)]
    [InlineData(Maria, null, 10, HttpStatusCode.BadRequest)]
    public async Task Rechaza_transferencias_invalidas_sin_cambiar_nada(
        string? origen, string? destino, decimal monto, HttpStatusCode esperado)
    {
        var antes = await _api.GetStringAsync("/api/cuentas");

        var respuesta = await TransferirAsync(origen, destino, monto);

        Assert.Equal(esperado, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.Equal(antes, await _api.GetStringAsync("/api/cuentas"));
        Assert.Equal(1, await EscalarAsync("SELECT COUNT(*) FROM dbo.Transferencias"));
    }

    [Fact]
    public async Task Responde_400_si_el_json_esta_mal_formado()
    {
        var respuesta = await _api.PostAsync(
            "/api/transferencias", new StringContent("{ mal", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Transferencias_simultaneas_no_sobregiran_la_cuenta()
    {
        // 42,500 alcanza para 8 transferencias de 5,000.
        var respuestas = await Task.WhenAll(
            Enumerable.Range(0, 20).Select(_ => TransferirAsync(Maria, Jose, 5000)));

        Assert.Equal(8, respuestas.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(12, respuestas.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity));
        await VerificarConsistenciaAsync();
    }

    [Fact]
    public async Task Transferencias_cruzadas_simultaneas_no_producen_interbloqueos()
    {
        var respuestas = await Task.WhenAll(Enumerable.Range(0, 40).Select(i =>
            i % 2 == 0 ? TransferirAsync(Maria, Jose, 10) : TransferirAsync(Jose, Maria, 10)));

        Assert.All(respuestas, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        await VerificarConsistenciaAsync();
    }

    private Task<HttpResponseMessage> TransferirAsync(string? origen, string? destino, decimal monto) =>
        _api.PostAsJsonAsync("/api/transferencias",
            new { cuentaOrigen = origen, cuentaDestino = destino, monto, descripcion = "Prueba" });

    private async Task VerificarConsistenciaAsync() =>
        Assert.Equal(0, await EscalarAsync("""
            SELECT COUNT(*) FROM dbo.Cuentas c
            WHERE c.Balance <> (SELECT SUM(CASE t.Tipo WHEN 'Credito' THEN t.Monto ELSE -t.Monto END)
                                FROM dbo.Transacciones t WHERE t.CuentaId = c.Id)
            """));

    private async Task<int> EscalarAsync(string sql)
    {
        await using var conexion = new SqlConnection(fixture.CadenaConexion);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(sql, conexion);
        return (int)(await comando.ExecuteScalarAsync())!;
    }
}
