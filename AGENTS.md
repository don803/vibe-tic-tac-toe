# AGENTS.md

Project intent: build a C# tic-tac-toe game that runs in the Windows 11 PowerShell 7 terminal. Work proceeds in four stages: requirements -> design -> task list -> implementation.

## Agent workflow
- Follow the stage order strictly. Do not jump ahead.
- Each stage produces a single Markdown file in `outputs/`.
- Keep outputs concise, complete, and actionable; prefer bullet lists and short paragraphs.
- Confirm stage completion before moving to the next stage.

## Stage outputs
- Requirements: `outputs/requirements.md`
  - User goals and constraints
  - Functional requirements
  - Non-functional requirements
  - Out of scope
  - Assumptions and open questions
- Design: `outputs/design.md`
  - High-level architecture and data flow
  - Core data structures
  - Key algorithms (e.g., win detection)
  - CLI/terminal UX flow for PowerShell 7
  - Error handling and edge cases
- Task list: `outputs/tasks.md`
  - Ordered, incremental tasks tied to design
  - Each task small enough to implement and test
  - Include acceptance criteria per task
- Implementation: `outputs/implementation.md`
  - Step-by-step implementation plan or checklist
  - C#/.NET version and build/run commands for PowerShell 7
  - Testing steps (manual or automated)

## PowerShell 7 and C# expectations
- Target Windows 11 PowerShell 7.
- Prefer .NET 8+ console app unless a specific version is requested.
- Provide commands for creating, building, and running the app from PowerShell.
- Keep runtime dependencies minimal (no GUI; terminal-only).

## Prompt authoring guidance
- Prompts should be clear, specific, and staged.
- Ask brief clarifying questions only when required to proceed.
- If information is missing, state assumptions and proceed.

## File naming
- When creating a prompt or output file markdown format is preferred and the file name should be created to match the template below.
YYYY-MM=DD_HHmmSS-<decription>.md
2026-01-04_072511-origin.md