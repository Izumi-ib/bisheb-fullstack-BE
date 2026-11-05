# 0001. Backend language and framework: C# + ASP.NET Core

Date: 2026-11-05 (decision originally made ~2026-10-03, during planning; documented retroactively — see CLAUDE.md's ADR rule on retroactive ADRs)

## Context

The thesis project needs a backend language/framework, chosen with a hard constraint: it has to be built solo, alongside full-time work as an SDET and ongoing coursework, over roughly a year and a half. A TypeScript/NestJS option was proposed first, on the theory that one language across frontend, backend, and the Playwright bots minimizes context-switching and lets types/validation schemas be shared.

## Options considered

- **TypeScript + NestJS**: one language end-to-end (frontend, backend, e2e bots), shared types and validation schemas possible across the stack. Cost: a new framework to learn on top of everything else, more boilerplate (modules, DI wiring) than the author has hands-on experience with.
- **C# + ASP.NET Core + EF Core + Postgres**: directly matches the author's day-job stack (they use C#/.NET and gRPC professionally). Framework idioms, EF Core, and the general ASP.NET Core project shape are already familiar, so less time is spent learning the tool itself. Cost: the stack now spans two languages (C# backend, TypeScript frontend/bots), so there's no automatic type sharing between them.

## Decision

C# + ASP.NET Core + EF Core + PostgreSQL. Deepening skill that's directly relevant to the author's actual job outweighs the "one language" convenience of the NestJS option, especially given the solo/time-constrained context — time saved not fighting an unfamiliar framework matters more here than cross-stack type sharing.

## Consequences

The API contract between frontend and backend has to be defined and kept in sync by hand (currently OpenAPI/Swagger). A `.proto`-based gRPC contract between internal services (api -> worker -> ai-service) was discussed as a later evolution stage once those services actually exist — it is not implemented yet and should not be assumed present. The Playwright e2e bots stay TypeScript regardless of this decision, matching the author's existing e2e workflow at work.
