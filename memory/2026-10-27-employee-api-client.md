# Employee API client caches the employee list

2026-10-27 · dev-b · verified 2026-12-10

`EmployeeApiClient.GetAllAsync` returns the whole employee list, former employees included. How it is kept depends on the `EmployeeDataCache` feature flag: on in `appsettings.json` (so Production), off in `appsettings.Test.json` and `appsettings.Development.json`.

Flag on:

- `IMemoryCache` key `employee-api:all`, lifetime `EmployeeApi:CacheExpirationMinutes` (default 60);
- a second copy under `employee-api:all:stale`, kept 12 hours. If a fetch fails and the stale copy exists, it is served with a warning in the log. With no copy at all, the exception goes to the caller;
- `EmployeeCacheRefresher` re-fetches the list every half lifetime, so requests rarely wait on a cold fetch;
- a static semaphore stops concurrent refreshes.

Flag off: no shared cache. The client is scoped, so each request fetches the list once and reuses it.

`GetByIdAsync` reads from the same list and returns `null` when the fetch fails, the same as for an unknown id.

So an Employee API outage shorter than 12 hours doesn't reach Production users; a longer one shows up as errors. And calling `GetAllAsync` several times in one request is cheap: don't pass an already fetched list through services just to save a call. `OnboardingFlowData.LoadWarningContext` catches a directory failure and shows flows without warnings.
