# DRLService.Api

This ASP.NET Core project targets .NET 10 and is intended to become the native API implementation for the service operations.

## Implementation status

The current code is only a forwarding prototype: its operation endpoints send requests to the existing legacy service. The user has rejected this architecture. **Do not use or deploy this prototype as the replacement API.** The native .NET 10 service and data-access implementations are not complete; the DataLayer's net10 target lacks required service implementations and verified EF Core mappings. Implementation is blocked until a safe schema/database fixture and the behavior needed to validate the existing contract are available.

No production credentials or database connection strings belong in this project. The eventual native API must implement its own authentication, request/response behavior, and streaming without depending on another service host.

## Run and inspect

```powershell
dotnet run --project .\DRLService.Api\DRLService.Api.csproj
```

The local HTTPS profile listens at `https://localhost:7209`. In Development, open the interactive API reference at `https://localhost:7209/swagger`; the raw OpenAPI document is at `https://localhost:7209/openapi/v1.json`. The reference documents request schemas for `SyncDeviceInformation`, `TestLogin`, and `Login`; sample request bodies are also in `DRLService.Api.http`. Use only test credentials and non-production data.

**A 502 is not fixed by Swagger.** The current forwarding prototype reads `LegacyWcf:BaseAddress` from `appsettings.json` (`https://localhost:14989/DRLServiceAPI.svc/`). A 502 indicates the configured downstream connection failed or returned an upstream 502; check that host's availability and the API process log for the `legacy backend request failed` exception. The Postman request also needs a JSON body (`Content-Type: application/json`); a request with `Content-Length: 0` has no payload.

This UI currently exercises the rejected forwarding prototype, not a native .NET 10 replacement. Do not deploy it as the replacement. The native operations, authentication, and verified data access are still pending; production use must wait until those are implemented and tested against safe fixtures.
