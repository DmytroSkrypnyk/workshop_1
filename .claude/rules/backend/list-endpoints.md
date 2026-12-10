---
paths:
  - "LeoHR.Server/**/*.cs"
---

# List endpoints

Tech lead's decision. Overrides the older "list endpoints are paged" rule.

## Page or plain array?

Page only lists that keep growing with the company: promotions, employees, all onboarding tasks.
Return a plain array when the list stays small by nature:

- the flows of one onboarding type (a few dozen at most),
- overdue knowledge evaluations (a handful at any time),
- flows starting in the next week.

If the task says "no paging" or "plain array", return `List<TDto>`. If it doesn't say, judge by growth and
state your choice in the MR.

## Plain array

```csharp
public async Task<Result<List<TypeFlowDto>>> GetFlows(int id)
{
    if (!await db.OnboardingTypes.AnyAsync(t => t.Id == id))
    {
        return Result.Fail(new NotFoundError(ResourceName, id));
    }

    return await db.OnboardingFlows
        .AsNoTracking()
        .Where(f => f.OnboardingTypeId == id)
        .OrderByDescending(f => f.StartDate)
        .ThenByDescending(f => f.Id)
        .Select(f => new TypeFlowDto(f.Id, f.FullName, f.StartDate))
        .ToListAsync();
}
```

- Controller returns `ActionResult<List<TDto>>`. No filter model unless the task needs parameters.
- An empty result is `200 []`, never 404. A missing parent (unknown type id) is `NotFoundError` → 404.

## Paged list

- Take a filter model derived from `BaseFilterModel` with `[FromQuery]`; return `PagedResult<TDto>`.
- Count with `CountAsync()` before paging.
- Page the way `PromotionQueryExtensions.Paginate` does: skip paging unless both `PageNumber` and `PageSize` are positive.

## Both kinds

- Start from the `DbSet` with `.AsNoTracking()`.
- Order exactly as the task says, then by `Id` as a tie-breaker so the order is stable.
- `Select` only the columns the DTO needs. No `Include` just to build a list row.
- Employee names come from the Employee API, not Postgres. Look them up once, after the query:
  `employeeLookup.GetNamesByIdsAsync(rows.Select(r => r.EmployeeId))`. Never one call per row.
- Add search or filters only when the task asks for them. `BaseFilterModel.SearchTerm` is not a reason to add search.
