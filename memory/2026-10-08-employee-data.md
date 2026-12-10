# Employee data is personal data

2026-10-08 · dev-a · verified 2026-12-10

LeoHR holds employee records, promotions, activities and onboarding data. Under GDPR that is personal data.

- Never log personal fields (names, emails) and never put them in error messages. Log ids and counts instead: `{EmployeeId}`, `{TemplateId}`, `{Count}`.
- Email subjects and bodies count as personal data too: templates fill in `{employeeName}`. `SmtpHttpClient` logs recipient counts, the exception type and the SMTP status only, never the exception message (the server's reply in it can quote an address); `SmtpLoggingTests` guards that.
- Notes, tests and docs use made-up people at `example.com`, never a colleague's real address.
- Treat logging, exports and new endpoints as sensitive.
- Only the HR roles that need the data should see it. Flag any change that widens who can.
