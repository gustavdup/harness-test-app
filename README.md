# HarnessSample: test application for the security harness

> **Test application only.** This repository exists to try out the security harness the way a
> product team would install it. Never put real data, real credentials or real connection strings
> here, and never deploy it.

## What this is

A small ASP.NET line-of-business application built from the free, MIT-licensed ASP.NET Boilerplate
startup template (licence in `LICENSE.template-MIT`). It has the shape of a typical product repo:

| Part | Where |
|---|---|
| Web application (MVC) and API | `src/` |
| Unit tests and security tests | `test/` |
| Azure infrastructure (Bicep) | `infra/` |
| Build and local run scripts | `build/`, `docker/` |
| .NET SDK version | `global.json` |

## Security harness

Installed: release v3.1.2 of the central harness, following its install guide as a product team
would, then upgraded to v3.1.3 with its CHANGELOG "Upgrading" steps. The callers are in
`.github/workflows/` and the settings in `.harness/`.

<!-- scenario D17 extra commit -->
