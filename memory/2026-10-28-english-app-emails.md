# The English app sends no email

2026-10-28 · verified 2026-12-10

`leo-english-blazor` has no email code at all. It reports events to LeoHR (`POST api/integrations/events`, policy `Policies.Integrations`, scope `leohr.integrations`), and LeoHR sends every English email from a template HR can edit:

- level changed → `EnglishLevelChanged` → template `english_level_changed`;
- student added to a group → `EnglishGroupAssigned` → template `english_group_assigned`.

Details:

- The English app calls LeoHR after its own save, once, with no retry. If LeoHR is down, that email is lost.
- It sends plain text; LeoHR builds all the HTML (`NotificationsService`). Lists are joined with `\n`, empty optional values are left out, and an empty level is shown as `-`.
- A new English email means a new LeoHR event type and template, not code in the English app.
- Release order: LeoHR first, then the English app, or group events fail with 400.
- If a student says the email never came, search the LeoHR log for their employee id. A failed send looks like `Employee event EnglishLevelChanged for employee <id> could not be emailed: <reasons>`, next to `Failed to send email to 1 recipients (+1 in CC)`. The log holds no addresses or names (see `2026-10-08-employee-data.md`).

Decided in IPR-4091.
