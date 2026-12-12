@AGENTS.md

# Entorno de desarrollo (contenedor Claude Code)

El stack de desarrollo corre en el mismo host, en la red Docker `kryonmu-dev`.
Los servicios se resuelven por nombre y **no hay socket de Docker**: no levantes
el stack, solo consume lo que ya esta corriendo.

| Servicio | Direccion | Uso |
| --- | --- | --- |
| OpenMU admin | `http://openmu:8080` | panel |
| Connect server | `openmu:44405` | login |
| Game servers | `openmu:55901-55906`, `openmu:45901-45906` | juego |
| Proxy / cliente | `http://proxy:8085` | WASM + `/ws`, health en `/healthz` |
| PostgreSQL | `postgres:5432` | base de datos `openmu` |

Credenciales de PostgreSQL: `SERVICE_USER_POSTGRES` /
`SERVICE_PASSWORD_POSTGRES` del recurso `open-mu:dev` en Coolify; no estan en
este repo.

## Compilar y probar

```sh
dotnet build src/MUnique.OpenMU.slnx
dotnet test tests/MUnique.OpenMU.Tests --no-build
```

El SDK es .NET 10 (`dotnet --info`). No instales otro. Compila una vez y usa
`--no-build` mientras no cambies codigo.

## Cliente E2E

Las pruebas del cliente estan en `../open-mu-browser-proxy/tests`. El cliente se
abre en `http://localhost:8085` (contexto seguro para WebGPU) mediante
`FORWARD_PORTS`; no uses `http://proxy:8085` para WebGPU. Cuenta de prueba:
`test400` / `123456`.
