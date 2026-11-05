# 0002. Cookie-based session auth instead of JWT for v1

Date: 2026-11-05 (decision originally made ~2026-10-05, during initial backend build; documented retroactively)

## Context

v1 needs basic sign up / sign in / sign out, with a single ASP.NET Core API serving a single browser-based SPA. There is no second backend service, no mobile/native client, and no third-party API consumer yet — the problems JWT-based auth is designed to solve don't exist yet in this project.

## Options considered

- **JWT + refresh tokens**: the industry-standard pattern, and necessary once there are multiple backend services that need to verify identity independently, or non-browser clients. Cost: real complexity for no current benefit — client-side token storage, a refresh flow, and a revocation story all need to be built and tested.
- **Cookie-based session** (`HttpOnly`, `SameSite=Lax`): simpler to implement and reason about when there's exactly one browser SPA talking to exactly one API. The server directly owns session lifetime (expiry, sliding expiration, revocation is just "delete the session"), with no token-refresh logic to write.

## Decision

Cookie-based session auth for v1: cookie name `bisheb_session`, `HttpOnly`, `SameSite=Lax`, 14-day sliding expiration (see `Program.cs`).

## Consequences

`SameSite=Lax` alone is not a complete CSRF defense for state-changing (non-GET) requests — an explicit antiforgery token is still needed and is a known, not-yet-closed gap (flagged in the Oct 5 code review, tracked as follow-up work rather than blocking this ADR). Revisiting auth — JWT, or SSO via an identity provider like Microsoft Entra ID for organization accounts — is a planned later evolution stage, triggered by multi-tenant/organization support appearing, not before.
