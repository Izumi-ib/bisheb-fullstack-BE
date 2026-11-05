# CLAUDE.md - Backend (be)

## Project context

This repository is part of an engineering diploma project (Computer Science, Software Engineering). See the `fe` repo's `CLAUDE.md` for the full product/thesis framing ("evolution of a product under growth", stage structure, scope discipline). This file covers backend-specific rules.

## Repositories

| Repo     | Purpose                                                        |
|----------|------------------------------------------------------------------|
| `fe`     | Frontend (React SPA).                                            |
| `be`     | This repo. Backend (ASP.NET Core).                                |
| `e2e`    | Playwright e2e tests and user-simulation bots (TypeScript).      |
| `gitops` | Deployment manifests (added later, Argo CD stage).               |

## Current stack (as actually wired up, not aspirational)

- ASP.NET Core 8, controllers (not minimal APIs)
- EF Core + PostgreSQL, code-first migrations
- Cookie-based auth (`bisheb_session`, `HttpOnly`, `SameSite=Lax`) — no JWT/refresh tokens in v1, deliberately
- SignalR (realtime, scaffolded, not yet used by a feature)
- Hangfire + Hangfire.PostgreSql (background jobs — package present, not yet used by a feature)
- MassTransit + RabbitMQ (event bus — package present, not yet used by a feature)
- Serilog (console + rolling file)
- Swashbuckle (OpenAPI/Swagger)
- .NET Aspire AppHost for local orchestration (currently fails to build in this dev environment — looks like a missing Aspire workload, not a code issue; unconfirmed, needs a look)

gRPC between internal services was discussed early in planning as a later-stage addition once `worker`/`ai-service` processes exist — not current architecture. Don't assume it's wired up.

## Process rules (project-wide, apply to all three repos)

- **Every PR must reference a Jira ticket key (`BI-123`) in its title.** Commit messages referencing the key are a nice-to-have, not required.
- **Every Jira ticket title starts with `[BE]`** (this repo) or `[FE]` (the frontend repo), so the backlog is scannable by repo at a glance.
- **Do not start non-trivial work without an existing ticket covering it.** If you're about to write more than a trivial fix, stop and either find the matching `BI-` ticket or create one first, then reference it in the PR. This project previously had substantial feature work built and pushed with no corresponding tickets — that's the failure mode this rule exists to prevent. When in doubt, create the ticket; a tiny bit of Jira overhead is cheaper than another untracked batch of work.
- No `Co-Authored-By: Claude` or similar AI-attribution trailers in commits or PRs (see the project-level `.claude/CLAUDE.md` for the full rule).

## ADRs — mandatory in this repo

Unlike `fe` (where ADRs are optional for now while `be` is the priority), **this repo requires an ADR for every significant backend decision**: choice of library/package, schema or migration strategy, auth approach, anything that trades off one approach against another. Being a solo project doesn't change this — ADRs exist so decisions survive past the moment they're made (defense questions, thesis chapters, future-you six months from now), not to simulate a team.

- Location: `docs/adr/NNNN-title.md`, numbered sequentially starting at `0001`.
- Format: Context, Options considered, Decision, Consequences. See `docs/adr/0000-template.md`.
- An ADR is part of the PR that makes the decision real, not a separate follow-up task.
- Retroactive ADRs are fine and expected for decisions already made before this rule existed (stack choice, cookie vs JWT, UTC storage, Hangfire/MassTransit inclusion) — write them honestly as "decided earlier, documented now," not as if they happened in sequence with everything else.

## Testing

- Unit tests in `tests/Bisheb.Tests.Unit`, next to the feature they cover.
- E2e tests live in the `e2e` repo, not here.
