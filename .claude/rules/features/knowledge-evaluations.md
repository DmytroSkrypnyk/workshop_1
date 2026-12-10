---
paths:
  - "LeoHR.Server/Features/KnowledgeEvaluations/**"
  - "leohr.client/src/app/promotions/**"
---

# Knowledge evaluations domain

- A knowledge evaluation belongs to a promotion. The employee is `evaluation.Promotion.EmployeeId`.
- The whole controller is behind `[FeatureGate(FeatureFlagNames.KnowledgeEvaluation)]`.
- `GET /api/knowledge-evaluations` uses `Policies.Manage`. A task saying "same access as GET /api/knowledge-evaluations"
  means `Policies.Manage`.
- `EvaluationDate` and `RequestedDate` are calendar days (`DateOnly`). Return them as `DateOnly`. The client compares
  them with HR's date as text (`"2026-12-10" < "2026-12-11"`), which breaks if a timestamp is sent instead.

## Overdue

An evaluation is overdue when all three hold:

1. `Status == KnowledgeEvaluationStatus.Planned`,
2. `EvaluationDate != null`,
3. `EvaluationDate < today`, where `today` is HR's date sent by the client.

`GET /api/knowledge-evaluations/overdue?today=` returns them oldest first, as a plain array.
