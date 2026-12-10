# Implementing a task

Tasks arrive as: a title `[Feature] What`, a user story, **Acceptance criteria**, and sometimes
**Notes from the tech lead**.

## Which source wins

1. Notes from the tech lead.
2. Acceptance criteria.
3. `.claude/rules/**`.
4. `CLAUDE.md` and `LeoHR.Server/README.md`.
5. Patterns in nearby code.

When a higher source contradicts a lower one, follow the higher one. Say so in the MR description.
Don't "fix" a task's explicit choice to match a generic rule. Example: the tech lead asks for a plain array and
`DateOnly`; don't return `PagedResult` and a UTC `DateTime` because CLAUDE.md once said so.

## Before writing code

- Turn every acceptance criterion into a checklist item. Include the exact route, fields, sort order, empty case,
  error case and access rule.
- "Follow the project's conventions" means read `.claude/rules/**` and copy the closest existing endpoint.
- Ambiguous wording ("in the coming week", "today") → find the precise criterion in the task, then use it literally:
  "from today to 7 days after today, both included" is `>= today && <= today.AddDays(7)`.

## Scope

- Build exactly what the criteria ask. No extra search, filters, paging or fields.
- Field names in the DTO follow the criteria's words: "flow id, the new hire's full name, start date" →
  `(int Id, string FullName, DateOnly StartDate)`.

## Done means

- Every checklist item is met. Re-read the criteria against the diff.
- "No tests needed. Build and format must pass" → run the commands in `.claude/rules/workflow/git-and-pr.md`
  and report their result.
