# 0005. User types: a single IsAdmin flag, no roles/organizations yet

**Status: Active — expected to change.** This documents what exists today, not a settled design; it's likely to be revisited once multi-tenant/organization support (discussed early in planning as a later SSO evolution stage) is introduced.

Date: 2026-11-05 (reflects the system as built during the Oct 3/5 scaffold and feature build; documented now)

## Context

`User` currently needs to distinguish, at minimum, between an ordinary account and one that can see admin metrics, and between an active and a deactivated account. There is no team/workspace/organization concept yet, so "roles" only ever means something at the level of a single user, never "role within an organization."

## Options considered

- **Two boolean flags directly on `User`** (`IsAdmin`, `IsActive`): minimal, matches exactly what v1 needs — one internal admin tier for metrics, one way to deactivate an account without deleting it. No extra tables, no role-assignment UI.
- **A proper `Role` enum/table** (`User`, `Admin`, possibly more tiers): more flexible and extensible, but nothing in v1 needs more than two states, and building the extensibility now would be speculative for a need that doesn't exist yet.
- **Full multi-tenant `Organization` + per-organization membership roles**: the eventual shape once organizations/SSO are built (discussed in early planning, not implemented), but far more than v1's single-user-account model needs.

## Decision

Two boolean flags for v1: `IsAdmin` gates the admin metrics endpoints (`AdminMetricsController`, checked fresh from the DB per request); `IsActive` lets an account be deactivated without deleting it (checked at sign-in). The seeded dev admin (`admin@bisheb.local`) is just a pre-made `IsAdmin=true` account, not a separate type. No `Role` table, no `Organization` concept exists.

## Consequences

Cheap to build and reason about now, but doesn't generalize: `IsAdmin` has no notion of "admin of which organization," and there's no way today to represent a user who manages one workspace but not another. A real migration (likely a `Role`/membership table scoped to an organization) is anticipated once multi-tenant/SSO work starts — this ADR should be revisited and likely superseded at that point, not treated as a long-term design.
