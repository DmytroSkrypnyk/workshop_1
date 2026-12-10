# CarriedFromPromotionId means two different things

2026-10-16 · dev-a · verified 2026-12-10

`EmployeeActivityEntity.CarriedFromPromotionId` is set by two writers in `PromotionActivitiesService`, and most code comments only describe the first:

- **Carry-over clone.** `AddCarryOverAsync` copies surplus points onto the next promotion as a new row, always `Approved`.
- **Adopted pending activity.** `AdoptOrphanedAsync` runs when a promotion is created. It moves the employee's `SelfReported` activities from a `Sent` promotion to the new one and sets the flag to the old promotion's id. So they show under "carried" on the promotion page (`PromotionMapper` maps `IsCarriedOver` from the flag). Activities with no promotion are adopted too, but get no flag.

What follows:

- Every read that filters `CarriedFromPromotionId == null` also hides adopted activities: the employee's own list (`EmployeeActivitiesService.GetAll`), `EmployeeActivityData.FindUserActivity`, `IntegrationOwned` and the duplicate checks in `ValidateDuplicateActivityAsync`.
- `RevertApprovalAsync` refuses any approved row with the flag, so an adopted activity can't be reverted once approved. Known gap, not fixed: an approved clone and an approved adopted activity look the same.
- To exclude clones from rows that aren't approved, check the status: clones are never `SelfReported` or `Planned`. Don't block other write paths on the flag; that blocks adopted activities by mistake.
- If a new write turns an adopted activity back into an editable one, clear the flag.
- `DeleteAllForPromotionsAsync` (leavers' promotions, from `PromotionsService.DeleteLeaversPromotions`) deletes every activity whose `PromotionId` is in the list, flagged or not.

Why this note exists: on 2026-10-16 a run that followed the "exclude carry-over clones" comments refused to reject an adopted activity. The run that cleared the flag was right.
