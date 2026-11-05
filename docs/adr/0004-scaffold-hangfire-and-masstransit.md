# 0004. Include Hangfire and MassTransit/RabbitMQ in the v1 scaffold, unused

Date: 2026-11-05 (decision originally made ~2026-10-03, in the initial `feat(BI-6)` scaffold commit; documented retroactively)

## Context

Two later evolution stages are already anticipated for this project: reminders at scale (needing a background job system to send many notifications around the same time without blocking the API) and splitting work into separate services later (`api` -> `worker` -> `ai-service`), which will need an event bus between them. Neither exists as a feature yet — no code currently schedules a Hangfire job or publishes a MassTransit message.

## Options considered

- **Add Hangfire/MassTransit later, only when a feature actually needs them**: avoids carrying unused dependencies, config, and (for Hangfire) a Postgres-backed storage schema that nothing uses yet. Cost: introducing a new piece of infrastructure mid-project, once reminders or multi-service work is actually being built, is a bigger and more disruptive change than scaffolding it in from day one.
- **Scaffold both into the solution now, with zero features using them**: keeps the eventual "reminders need a queue" and "services need to talk to each other" stages cheap to start, since the plumbing already exists. Cost: unused dependencies sit in the codebase in the meantime, including whatever vulnerability advisories they carry (e.g. `dotnet build` already surfaces a moderate-severity NU1902 warning for `OpenTelemetry.Exporter.OpenTelemetryProtocol`, pulled in transitively).

## Decision

Scaffold Hangfire + Hangfire.PostgreSql (background jobs) and MassTransit + MassTransit.RabbitMQ (event bus) now, unused. This was a day-one decision baked directly into the original scaffold commit, made before this ADR process existed — documented here rather than revisited, since removing already-working scaffolding at this point would cost more than it saves.

## Consequences

Both packages currently sit in the codebase unused. This is intentional and should not be mistaken for "the reminders/scaling stage is already implemented" when scoping future work — no job is scheduled, no message is published, nothing consumes the RabbitMQ connection yet. Dependency vulnerability warnings from these packages' transitive dependencies should still be monitored even while unused, since NuGet restore resolves and ships them regardless of whether the code paths that use them have been written.
