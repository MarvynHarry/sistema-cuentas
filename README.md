# Sistema de cuentas

API en .NET 10 y SQL Server para consultar cuentas, ver sus transacciones y transferir dinero entre ellas.

| Entregable | Ubicación |
|---|---|
| Script de tablas | [`database/01-esquema.sql`](database/01-esquema.sql) |
| Datos de prueba | [`database/02-datos-prueba.sql`](database/02-datos-prueba.sql) |
| Proyecto .NET | [`src/SistemaCuentas.Api`](src/SistemaCuentas.Api) |
| Dockerfile | [`Dockerfile`](Dockerfile) |
| Colección de Postman (adicional) | [`postman/SistemaCuentas.postman_collection.json`](postman/SistemaCuentas.postman_collection.json) |

## Cómo ejecutarlo

Solo se necesita Docker y un SQL Server 2019 o superior. Los comandos se ejecutan desde la raíz del proyecto, en Bash o zsh.

### 1. Base de datos

**Si ya tiene un SQL Server:** ejecute en SSMS o Azure Data Studio `01-esquema.sql` y luego `02-datos-prueba.sql`.

> `01-esquema.sql` crea la base de datos `SistemaCuentas`. Si ya existe, elimina y vuelve a crear sus tablas.

**Si no tiene uno**, puede levantarlo en Docker (la contraseña es solo de ejemplo):

```bash
docker run -d --name sql-cuentas --platform linux/amd64 -p 1433:1433 -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='Prueba_Local123' -v "$PWD/database:/database:ro" mcr.microsoft.com/mssql/server:2022-latest
```

Espere unos 30 segundos a que inicie y ejecute los scripts:

```bash
docker exec sql-cuentas /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'Prueba_Local123' -C -b -i /database/01-esquema.sql -i /database/02-datos-prueba.sql
```

### 2. API

```bash
docker build -t sistema-cuentas .
```

```bash
docker run --rm -p 8080:8080 --add-host=host.docker.internal:host-gateway -e ConnectionStrings__SistemaCuentas='Server=host.docker.internal,1433;Database=SistemaCuentas;User Id=sa;Password=Prueba_Local123;TrustServerCertificate=True' sistema-cuentas
```

Si usa otro servidor, ajuste la cadena de conexión.

### 3. Probarla

- **Swagger:** abra <http://localhost:8080/swagger>. La transferencia trae un ejemplo listo para ejecutar.
- **Postman:** use **Import** y seleccione `postman/SistemaCuentas.postman_collection.json`. Incluye los tres endpoints y los casos de error, con validaciones automáticas. Si la API usa otra dirección, cambie la variable `baseUrl`.

<details>
<summary>Ejecutar sin Docker (requiere el SDK de .NET 10)</summary>

```bash
ConnectionStrings__SistemaCuentas='Server=localhost,1433;Database=SistemaCuentas;User Id=sa;Password=Prueba_Local123;TrustServerCertificate=True' dotnet run --project src/SistemaCuentas.Api
```

</details>

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/cuentas` | Todas las cuentas |
| GET | `/api/cuentas/{numeroCuenta}/transacciones?pagina=1&tamano=20` | Transacciones de una cuenta, de la más reciente a la más antigua |
| POST | `/api/transferencias` | Transferencia entre dos cuentas |

```bash
curl http://localhost:8080/api/cuentas
```

```bash
curl http://localhost:8080/api/cuentas/1000000001/transacciones
```

```bash
curl -X POST http://localhost:8080/api/transferencias -H 'Content-Type: application/json' -d '{"cuentaOrigen":"1000000001","cuentaDestino":"1000000002","monto":1500.50,"descripcion":"Pago de préstamo"}'
```

Los errores usan el formato estándar `application/problem+json`:

| Código | Cuándo |
|---|---|
| 400 | Datos inválidos: monto menor o igual a cero, más de dos decimales, misma cuenta |
| 404 | La cuenta no existe |
| 422 | Balance insuficiente, cuenta inactiva o monedas distintas |

Los datos de prueba incluyen una cuenta en dólares (`2000000001`) y una inactiva (`1000000004`) para probar estos casos.

## Modelo de datos

```mermaid
erDiagram
    Clientes ||--o{ Cuentas : tiene
    Cuentas ||--o{ Transacciones : registra
    Cuentas ||--o{ Transferencias : "origen / destino"
    Transferencias ||--|{ Transacciones : genera
```

Además de lo pedido, agregué:

- **Clientes**: un cliente puede tener varias cuentas, así que su nombre se guarda una sola vez. La API lo devuelve junto a cada cuenta.
- **Transferencias**: une el débito y el crédito de una misma operación.
- **Moneda y Activa** en Cuentas; **Tipo y BalanceResultante** en Transacciones.

## Decisiones técnicas

- **Todo o nada**: los dos balances y los dos movimientos se guardan en una sola transacción de base de datos.
- **Concurrencia**: las dos cuentas se bloquean (`UPDLOCK`) antes de leer el balance, así dos transferencias simultáneas no pueden gastar el mismo dinero. Se bloquean siempre en el mismo orden para evitar interbloqueos.
- **Doble protección**: las reglas están en el dominio y también como restricciones en la base de datos (por ejemplo, `Balance >= 0`).
- **Organización**: un solo proyecto con carpetas por capa y un tipo por archivo.

| Carpeta | Responsabilidad |
|---|---|
| `Controllers` | Recibir las peticiones HTTP |
| `Aplicacion` | Casos de uso, DTOs e interfaces |
| `Dominio` | Entidades con sus reglas de negocio y excepciones |
| `Infraestructura` | Acceso a SQL Server con Entity Framework Core |
| `Configuracion` | Inyección de dependencias, errores y Swagger |

- **SOLID**: cuentas y transferencias tienen servicios y repositorios separados, y los controladores y servicios dependen de interfaces. Las reglas viven en las entidades: una `Cuenta` solo cambia su balance con `Debitar` y `Acreditar`.

Quedó fuera del alcance, y sería necesario en producción: autenticación y autorización, una clave de idempotencia para que un reintento no duplique una transferencia, y un usuario de base de datos con permisos mínimos en lugar de `sa`.

## Pruebas

Requieren el SDK de .NET 10 y Docker en ejecución: levantan un SQL Server temporal y usan los mismos scripts de `database/`.

```bash
dotnet test
```
