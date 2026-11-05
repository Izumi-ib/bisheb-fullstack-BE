# 0003. Store datetimes in UTC, display in browser-local time

Date: 2026-11-05 (decision originally made ~2026-10-05, during initial backend build; documented retroactively)

## Context

Tasks and events carry due dates and times. Users may be in different timezones, and the backend needs an unambiguous way to store a point in time without needing to separately track which timezone each value was entered in.

## Options considered

- **Store datetimes as given by the client, "local"/unspecified-kind**: simplest to write naively, but ambiguous — a local-looking timestamp has no defined meaning without also recording which timezone it's local to. In practice this failed immediately: Npgsql rejects `DateTime` values with `Kind=Unspecified` outright, which surfaced as a real bug during initial development rather than a theoretical concern.
- **Store everything in UTC; convert to the viewer's local timezone only at display time**: standard practice for this exact problem. Unambiguous in storage, correct for any viewer regardless of their timezone.

## Decision

UTC storage throughout the backend. A global EF Core `DateTime` converter enforces this at the persistence boundary (this is also what fixed the Npgsql `Kind=Unspecified` rejection). The frontend owns converting to/from the browser's local time for display, and must always send timestamps with an explicit UTC offset (a trailing `Z` or `+hh:mm`) — never a bare, offset-less string.

## Consequences

If the frontend ever sends a bare "local-looking" string with no offset, the current converter will silently treat it as UTC rather than rejecting it — this would silently shift a user's displayed time by their timezone offset, and is not yet caught by a test. This is a known follow-up (add an explicit check or a regression test asserting the converter rejects/flags offset-less input), not something this ADR claims is already closed.
