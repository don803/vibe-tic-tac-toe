# Tic-Tac-Toe

This workspace was created with `codex_begin` and is intended for a Codex-driven discussion/project.

## Structure
- `prompts/` — put your input prompts here (Markdown)
- `outputs/` — generated responses and reports (Markdown, PDF if you export)

## Typical Flow
1. Create a prompt file in `prompts/`, e.g.:
   ```bash
   code "prompts/2026-01-04_0723-topic.md"
   ```
2. Start Codex in this folder (already initialized) and run your session.
3. Save the response to `outputs/` (you can copy/paste or redirect Codex output).
4. Commit changes:
   ```bash
   git add prompts outputs
   git commit -m "Add session: 2026-01-04_0723 topic"
   ```

## Notes
- This directory has been initialized with `codex /init`.
- You can open files with VS Code from WSL:
  ```bash
  code README.md
  ```
# vibe-tic-tac-toe
