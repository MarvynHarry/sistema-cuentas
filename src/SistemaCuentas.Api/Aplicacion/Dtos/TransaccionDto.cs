using System.Text.Json.Serialization;
using SistemaCuentas.Api.Dominio.Entidades;

namespace SistemaCuentas.Api.Aplicacion.Dtos;

public record TransaccionDto(
    int Id,
    DateTimeOffset Fecha,
    [property: JsonConverter(typeof(JsonStringEnumConverter<TipoTransaccion>))] TipoTransaccion Tipo,
    string Descripcion,
    decimal Monto,
    decimal BalanceResultante,
    int? TransferenciaId);
