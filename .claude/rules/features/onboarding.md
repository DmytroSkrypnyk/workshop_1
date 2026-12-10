---
paths:
  - "LeoHR.Server/Features/OnboardingFlows/**"
  - "LeoHR.Server/Features/OnboardingTypes/**"
  - "LeoHR.Server/Features/OnboardingTemplates/**"
  - "LeoHR.Server/Features/OnboardingSettings/**"
  - "LeoHR.Server/Shared/Onboarding/**"
  - "leohr.client/src/app/onboarding/**"
---

# Onboarding domain

## Terms

- **Type** (`OnboardingTypeEntity`): a reusable kind of onboarding, built from templates.
- **Flow** (`OnboardingFlowEntity`): one new hire's onboarding. `OnboardingTypeId` is the type it was created from.
  `FullName` is the new hire's name, stored in Postgres. The new hire is often not in the Employee API yet.
- **Responsible person**: `ResponsiblePersonId` on the flow, an Employee API id. Resolve the name with
  `employeeLookup.GetNamesByIdsAsync`.
- **Task**: a step inside a flow, with a `DueDate` and an optional assignee.

## Dates

- `StartDate` and `DueDate` are calendar days (`DateOnly`). Return them as `DateOnly`, never a UTC timestamp.
  See `.claude/rules/backend/api-dates.md`.

## Access

- `OnboardingTypesController` and `OnboardingFlowsController` require `OnboardingWrite` at class level.
- "Onboarding admins only, not every onboarding HR" means adding `Policies.OnboardingAdmin` on the action.

## Slice boundaries

- The Types slice may read `db.OnboardingFlows` (`AsNoTracking`) to list a type's flows. It must not write flows.
- Writes to flows go through the Flows slice or a `Shared/Onboarding/` interface it implements.

## Endpoints that already exist (don't duplicate)

- `GET /api/onboarding/types/{id}/flows`: flows created from a type, newest start date first, plain array.
- `GET /api/onboarding/flows/starting-soon?today=`: flows starting from today to today + 7, both ends included,
  earliest first, with the responsible person's name.
