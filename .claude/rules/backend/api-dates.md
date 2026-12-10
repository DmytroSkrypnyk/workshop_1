---
paths:
  - "LeoHR.Server/**/*.cs"
---

# Dates in the API

Tech lead's decision. Overrides the older "API dates are UTC `DateTime`" rule.

## Calendar day or moment?

Decide what the value means, then pick the type.

| Meaning | Examples | Type in the response DTO | JSON |
|---|---|---|---|
| A calendar day | flow `StartDate`, evaluation `EvaluationDate`, task `DueDate`, birthday | `DateOnly` | `"2026-11-19"` |
| A moment in time | `CreatedAt`, `UpdatedAt`, `DoneAt`, sent-at | `DateTime` in UTC | `"2026-11-19T08:30:00Z"` |

- Return a calendar day as `DateOnly`, the same type the entity stores. Don't convert it with
  `ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)`: the browser turns that into a local timestamp, and west of UTC
  it shows as the day before.
- Return a moment as `DateTime` with `DateTimeKind.Utc`.
- Existing DTOs already follow this: `EmployeeDto`, `KnowledgeEvaluationDto`, `OnboardingFlowDto`.

## "Today" comes from the client

The server runs in UTC. HR works in local time. Near midnight they disagree about the date.

- When a rule depends on today's date (overdue, starting soon, due today), the client sends HR's date.
- Take it as a `DateOnly` query parameter named `today`, e.g. `GET /api/knowledge-evaluations/overdue?today=2026-12-10`.
- Explain why once, with a one-line `//` comment on the service method. Don't repeat it elsewhere.
- Make it required when the endpoint is meaningless without it:
  `[FromQuery, BindRequired] DateOnly today` on the action, or `[Required] DateOnly? Today = null` on a filter model.
  A plain `DateOnly` without `BindRequired` silently becomes `0001-01-01`.
- Never use `DateTime.Now`, `DateTime.Today` or `DateOnly.FromDateTime(DateTime.UtcNow)` for an HR-facing date rule.
  The UTC fallback in `OnboardingTaskQueries.TodayFor` is legacy; don't copy it.
- Compare `DateOnly` with `DateOnly` in the query. Don't mix in `DateTime`.

## Ranges

- Put window sizes in named constants: `private const int StartingSoonWindowDays = 7;`.
- "From today to 7 days after today, both included" is `d >= today && d <= today.AddDays(7)`.
