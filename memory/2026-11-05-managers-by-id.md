# Managers are found by Employee API id, not by name

2026-11-05 · dev-c · verified 2026-12-10

The Employee API returns `managerId` and `hrManagerId`. It matches the manager's name to an employee itself, and leaves the id empty when the name is ambiguous. LeoHR works with ids only:

- `ManagerId` / `HrManagerId` go `EmployeeJson` → `ApiEmployee` → `EmployeeRef`.
- `EmailService` resolves the HR manager, the project manager and each one's own manager (`HrManagersManager`, `ProjectManagersManager`) with `IEmployeeLookup.GetByIdAsync`.
- `IEmployeeLookup.GetByIdAsync` returns active people only. `IEmployeeApiClient.GetByIdAsync` and `IEmployeeLookup.GetNamesByIdsAsync` include former employees, for history screens. A manager who has left is not emailed.
- An unresolved role (no id, a manager who has left, or no email) is dropped with a warning: `Email {TemplateId} for employee {EmployeeId} is sent without {Role}: no active person found`. If no To recipient is left, the send fails with a `BusinessRuleError` (400).
- The name lookups `GetEmailsByFullNamesAsync`, `GetActiveByFullNameAsync` and `FindSingleEmailByName` are gone. Names are kept only for display, filters and the promotion's `HrManager` snapshot.

Why: with name matching, a renamed manager or a namesake made emails go out without them, or to the wrong person.

Known gap: a renamed manager is still missed until the Employee API matches the new name, because the HR spreadsheet keeps the old one. Accepted for now.

IPR-4126. This note replaces `2026-11-08-manager-lookup.md`, which said leavers still get the email; the code never did that.
