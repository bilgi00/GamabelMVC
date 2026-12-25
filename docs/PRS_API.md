# PRS API

The application exposes one API under `/api/prs`. Controllers, services, and
API contracts live under the `PRS/Api` source folders.

The API reads the existing database through the server-side
`ConnectionStrings:MyConnection` setting. It does not create, update, or delete
database records. `POST /api/prs/auth/login` only reads an active user's
credentials and issues a token; the remaining endpoints are `GET` requests.
The API does not run schema migrations.

## Configuration

Configure these values in the server's environment or secret manager:

| Setting | Purpose |
|---|---|
| `ConnectionStrings__MyConnection` | Existing MySQL database connection |
| `PrsApi__Jwt__SigningKey` | Secret key containing at least 32 UTF-8 bytes |
| `PrsApi__TrustedProxies__0`, `PrsApi__TrustedProxies__1`, ... | Optional trusted proxy IP addresses |

For compatibility with an existing deployment, `MobileApi__Jwt__SigningKey`
is accepted if the new PRS setting is absent. Prefer the PRS setting for new
deployments. Never put the signing key or database credentials in source,
client applications, `.http` requests, or API responses.

The readiness endpoint is `GET /api/prs/health`. It checks the signing-key
configuration, database connectivity, and pending EF Core migrations; it does
not apply migrations. A missing or invalid signing key causes protected API
requests to return `503 Service Unavailable`.
The OpenAPI document is available at `/openapi/v1.json`.

The previous deployment report recorded a public `503` caused by a missing
signing key and noted that no hosting-panel change had been made. If that
deployment is still active, set the key in the hosting environment and restart
the application before expecting protected routes to work.

## Routes

Production base URL: `https://gamabel.xyz/api/prs/`.

| Method | Route | Authentication | Database behavior |
|---|---|---|---|
| `GET` | `health` | Anonymous | Readiness/connectivity checks only |
| `POST` | `auth/login` | Anonymous | Reads `stk_Kullanici`; verifies an active BCrypt hash |
| `GET` | `users` | Bearer token, `Admin` role | Reads safe fields from `stok_sayim_kullanicilari` |
| `GET` | `personeller` | Bearer token, `Admin` role | Reads active rows from `personeller` |
| `GET` | `birimler` | Bearer token, `Admin` role | Reads `id` and `birim_adi` from `birimler` |
| `GET` | `counts` | Bearer token | Reads stock-count sessions |
| `GET` | `products` | Bearer token | Reads active rows from `stk_Urun` |
| `GET` | `counts/{id}/system-stock` | Bearer token | Reads the count and its system-stock rows |
| `GET` | `counts/{id}/movements` | Bearer token | Reads non-cancelled count movements |

All data routes use the server's configured database connection. The client
must not connect to MySQL directly. Errors use `application/problem+json`.
Login tokens expire after 30 minutes; send them as
`Authorization: Bearer <accessToken>` on protected requests.

## Login account

The API does not create or seed accounts. The supplied `test` / `test`
credentials work only if an already-existing, active row in `stk_Kullanici`
has username `test` and a BCrypt hash matching that password. Plain-text
passwords are rejected. Because database access for this setup is read-only,
this documentation and the application do not insert or reset that account.
Do not use the test password in production.

## Request examples

The [HTTP request collection](../prs-api.http) contains examples for the routes.
Set `PRS_API_USERNAME` and `PRS_API_PASSWORD` in the local process environment
to try login without saving credentials in the repository. The protected
examples use a token copied from a successful login.

## Verification

Run the API and Excel unit tests from the solution root:

```powershell
dotnet test .\gamabelmvc.PrsApi.Tests\gamabelmvc.PrsApi.Tests.csproj
```

Tests use in-memory fakes and do not write to the configured database. The
readiness endpoint can be checked separately with:

```http
GET https://gamabel.xyz/api/prs/health
```
