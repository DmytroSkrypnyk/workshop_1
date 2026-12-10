# Commits, pushes and pull requests

## Before every commit

Run both and fix what they report. CI fails on either.

```bash
dotnet build LeoHR.Server/LeoHR.Server.csproj
dotnet format LeoHR.Server/LeoHR.Server.csproj --verify-no-changes --severity warn
```

For frontend changes also run `npm run lint` and `npm run format:check` in `leohr.client/`.

## Commits

- One use case per commit. A follow-up fix across several endpoints may be one commit.
- Subject in imperative mood, under 72 characters, no trailing period.
  Example: `Add endpoint listing onboarding flows starting soon`.
- No `Co-authored-by` trailer.
- Don't commit build output (`obj/`, `bin/`, `wwwroot/`), `secrets.*.json` or `.claude/settings.local.json`.

## Workshop branches and PRs

- Branch name: `ws/<name>-task<N>`, cut from `main`.
- Push to your fork (`origin`). Open the PR against `romamalyi/workshop_1`, base `main`,
  head `<github-user>:ws/<name>-task<N>`.
- PR title: `<name> · task <N>`.
- Commit or push only when the user asks.
