---
name: e2e-test
description: Run this project's Playwright E2E test suite (dotnet test Tests/EWorkflow.Tests.csproj), which boots the real app and drives a real headless browser against it, then report pass/fail plainly. Use before /code-review or before committing any change that touches Views, Controllers, routing, or the login/approval workflow.
---

Run this project's Playwright end-to-end test suite and report the result. Don't skip steps or summarize failures away — the point of this skill is to catch things a code-only review can't (broken navigation, wrong selectors, forms that don't actually submit).

## Steps

1. Confirm the dev database is running:
   ```bash
   docker ps --format '{{.Names}}' | grep -q eworkflow-mssql
   ```
   If it's not running, tell the user to run `docker compose up -d mssql` first and stop there — don't try to start it yourself silently, and don't skip the tests.

2. Run the suite from the repo root:
   ```bash
   dotnet test Tests/EWorkflow.Tests.csproj
   ```
   This uses `Tests/PlaywrightWebApplicationFactory.cs` to boot the real app with Kestrel on a real local port (a .NET 10 feature — `WebApplicationFactory<T>.UseKestrel()`), then `Tests/LeaveRequestE2ETests.cs` drives a real headless Chromium browser against it via Playwright. This is a materially different check than `/code-review` — it catches things that only show up when a real browser actually clicks through the app (wrong CSS selectors, a button that submits the wrong form, a redirect that goes nowhere), not just bugs visible by reading the diff.

3. Report the result plainly:
   - All passed: say so in one line and name what was exercised (e.g. "login → submit leave request → confirm it's listed").
   - Any failed: paste the actual failure message/stack trace from the output. Don't just say "a test failed" — the person reading needs the real error to know what broke.

4. If a test fails, do not proceed to `/code-review` or `git commit` on your own initiative — report the failure and let the user decide whether to fix it first or proceed anyway.

## Known gotchas (so you don't re-diagnose them from scratch)

- **Chromium needs system libraries** (`libnspr4`, `libnss3`, `libasound2` / `libasound2t64` depending on distro version) that aren't part of the .NET SDK. If `dotnet test` fails with `error while loading shared libraries`, that's this — tell the user to install them (`sudo apt-get install -y libnspr4 libnss3 libasound2t64`), don't try to work around it yourself.
- **The topbar's "登出" button is also `button[type='submit']`.** It has a fixed `id="logout-btn"` in `_Layout.cshtml` precisely so tests can avoid it — select a page's own submit button with `button[type='submit']:not(#logout-btn)`, not by scoping to a content-area class (e.g. `.ew-main`), which only works by coincidence of the current layout and breaks again if the markup shifts.
- **No isolated test database** — these tests run against the same dev MSSQL container used for manual testing (`ConnectionStrings:Default` from `appsettings.Development.json`, same as `dotnet run`). If a failure looks like stale/leftover data rather than a real bug, that's why; this is a deliberate simplicity tradeoff for this project, not a bug in the test setup.
