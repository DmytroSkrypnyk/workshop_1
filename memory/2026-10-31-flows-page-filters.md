# Flows page search and filters run in the browser

2026-10-31 · dev-c · verified 2026-12-10

IPR-4071 is done. The Onboarding Flows page (`OnboardingPageComponent`) loads every flow once and filters the list in the browser:

- Search by the new hire's name, as you type.
- Status filter (Created, Created — Unresolved, Completed). Default: the active statuses only, so completed flows show only when selected.
- Responsible HR filter. Default: the signed-in HR's own flows, from `DefaultHrFilterService`, the same as on Employees and Promotions. Until that default is known the list stays hidden, so it never shows other HRs' flows first.
- Both filters use the shared `app-multi-select-filter` (IPR-4009). Search and filters combine.
- State lives in the URL (`searchTerm`, `status`, `responsible`). A missing param means the default; `all` keeps every option. The flow and task pages carry them in `FlowNavigationState`, so their back link restores the view.
- With no match: "No flows match your filters". With no flows at all: "No onboarding flows yet".

Why in the browser: the users are one company's HR team, and the page already loads every flow for its summary cards. Move filtering to the server (a paged endpoint, per the list-endpoint rule) only if that load becomes slow.
