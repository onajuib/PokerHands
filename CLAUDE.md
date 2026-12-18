# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

**Keep every file you write as small and simple as possible.** A human reviews it on a time limit. No extra comments or features beyond what was asked.

- You must follow clean code and SOLID principles.
- Depend on abstractions (interfaces), not concrete classes.
- Keep it simple. Choose the simplest solution that works.
- Do not add packages unless they are clearly needed. Ask first.
- Match the existing structure and conventions. Do not add new projects or layers without asking.
- Make small, focused changes, and build and test after each one.
- Dont add comments unless asked to.
- API: `cd api && func start` (C# Azure Functions, port 7071)
- Web: `cd web && npm install && npm run dev` (React + Vite, proxies `/api` to 7071)
- Game logic goes in `bll/` (PokerHands.Bll), unit tests in `tests/` (xUnit). Run `dotnet test`. The API stays thin.
- Web tests: `cd web && npm test` (Vitest + Testing Library).
- Copy `api/EvaluateHandsFunction.cs` to add an endpoint; call it with `fetch("/api/<route>")`.
