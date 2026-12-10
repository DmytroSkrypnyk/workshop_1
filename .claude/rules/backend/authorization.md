---
paths:
  - "LeoHR.Server/Features/**/*Controller.cs"
---

# Authorization on controller actions

Policies are defined in `Shared/Extensions/Authentication/Policies.cs` and registered in `Program.cs`.
The claim checks behind them are in `ClaimsPrincipalExtensions.cs`.

| Policy | Passes when the user has |
|---|---|
| `Default` (bare `[Authorize]`) | any signed-in user with a user id |
| `ManageRead` | `LeoHRManage` claim: Read, Write or ReadWrite |
| `Manage` | `LeoHRManage` claim: Write or ReadWrite |
| `ManageAdmin` | `LeoHRManage` claim: ReadWrite |
| `OnboardingTasks` | onboarding read access, or at least one task assigned |
| `OnboardingWrite` | `LeoHROnboarding` claim: Write or ReadWrite |
| `OnboardingAdmin` | `LeoHROnboarding` claim: ReadWrite |

## Mapping task wording to a policy

- "Same access as `GET /api/x`" → copy the policy of that exact action. Don't pick a "better" one.
- "Only onboarding admins, not every onboarding HR" → `[Authorize(Policy = nameof(Policies.OnboardingAdmin))]`
  on the action.
- No wording about access → use the controller's class-level policy and add nothing.

## How the attributes combine

- A class-level and an action-level `[Authorize(Policy = ...)]` both apply. The user must pass both.
- `OnboardingAdmin` (ReadWrite) is a subset of `OnboardingWrite` (Write or ReadWrite), so adding it on an action of an
  `OnboardingWrite` controller narrows access correctly. Check the subset relation before combining other policies.
- `[FeatureGate(...)]` on the controller also gates new actions. Don't repeat it per action.
- Resource-level checks (own tasks, own promotions) go in the service and return a `Result` failure.

## Action shape

```csharp
[HttpGet("overdue")]
[Authorize(Policy = nameof(Policies.Manage))]
public async Task<ActionResult<List<OverdueKnowledgeEvaluationDto>>> GetOverdue(
    [FromQuery, BindRequired] DateOnly today)
{
    Result<List<OverdueKnowledgeEvaluationDto>> result = await service.GetOverdue(today);
    return result.ToActionResult();
}
```

- Return `ActionResult<T>`, never bare `IActionResult`.
- One service call, then `.ToActionResult()`. No logic or mapping in the controller.
