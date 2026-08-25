# Project

Simple Electronic Approval System (電子簽核系統).

# Developer

I know:
- C
- PHP
- Laravel
- SQL
- HTML

I am learning:
- C#
- ASP.NET Core
- JavaScript

When teaching me C# or JavaScript, compare with PHP/Laravel when useful.

# Coding Rules

## Spirit

- Simple first
- Explicit over clever
- Minimum abstraction
- Easy to read

Prefer simple code over sophisticated code. If two solutions are reasonable, choose the simpler one.

Security must not be sacrificed for simplicity.

## Enforcement

These are concrete, non-negotiable unless I explicitly ask otherwise:

- One project for the whole solution. Do not split into Class Libraries / layered projects.
- Do NOT use: Repository/UnitOfWork wrapping EF Core, MediatR, AutoMapper, FluentValidation, an interface with only one implementation, Clean Architecture style layering, npm/webpack/vite, React/Vue/jQuery.
- Use built-in .NET features and Vanilla JavaScript instead of extra libraries.
- If a file exceeds ~200 lines or a method exceeds ~30 lines, treat it as a signal to reconsider the design — not an automatic trigger to split.
- Break a LINQ chain into multiple lines (or a foreach) once it exceeds 3 chained operators.
- Use `var` only when the type is obvious from the right-hand side (e.g. `new X()`). Write the explicit type otherwise.
- When a single line/lambda does more than one thing (e.g. look something up *and* use it), extract the inner expression into a named variable first (Extract Variable / Introduce Explaining Variable) so each line reads as one step.

# Development Workflow

For each feature: Plan → Implement → Test → Review → Fix.

Do not implement the whole system at once. Work on one small feature at a time.

## Plan

Before coding, briefly explain:
- What we are going to do
- Files to change
- Database changes
- Important security concerns

Do not write code yet.

## Implement

Implement only the planned feature. Keep the code simple.

After implementation, briefly explain:
- What changed
- Important C# / JavaScript concepts introduced
- How to test it

## Review

Review the code for:
- Bugs
- Security
- Unnecessary complexity
- Readability — could someone brand new to C#/JavaScript follow this without
  outside help? If a piece of syntax or a library feature needs a mental leap,
  flag it, don't just leave it because it's "standard practice"
- Maintainability

Do not rewrite everything unless necessary.

## Independent review

For security-sensitive or otherwise risky features (auth, permissions,
anything touching money/approval state), run `/code-review` before
committing — a second, independent pass on top of the inline review.

If the change touches Views, Controllers, routing, or the login/approval
workflow, run `/e2e-test` first, before `/code-review`. It boots the real
app and drives a real browser through it, which catches things a code-only
review can't (a broken selector, a button wired to the wrong form, a
redirect that goes nowhere).

# Learning

I am learning C# and JavaScript while building this system. Do not just give me code.

For important new concepts, briefly explain:
- What it does
- Why we use it
- PHP/Laravel equivalent, if useful

Do not give long tutorials unless I ask.

## Comments

Write these explanations as comments in the code itself, next to the line or block they explain — not only in chat. I want to be able to reread the file later and still understand it without asking you again.

This overrides the usual "avoid comments, let names speak for themselves" default. Keep each comment short (1-3 lines); if a fuller walkthrough is needed, give it in chat instead of bloating the file.

# Important

The goal is not the most advanced architecture. The goal is:

**Simple + Secure + Easy to Understand**

I should be able to read and understand the code without Claude.
