# Task List: Tic-Tac-Toe (C# / PowerShell 7)

## Task 1: Initialize project skeleton
Acceptance criteria:
- .NET 8+ console app created.
- Single executable project builds and runs in PowerShell 7.

## Task 2: Define core domain models
Acceptance criteria:
- Enums for Player, GameMode, Difficulty, GameStatus exist.
- Board representation (9-cell array) defined and initialized.
- Unit tests validate initial state is empty and in progress.

## Task 3: Implement win/draw detection
Acceptance criteria:
- Win detection covers rows, columns, and diagonals.
- Draw detection returns true when board is full and no winner.
- Unit tests cover all win lines and a draw case.

## Task 4: Implement move validation and application
Acceptance criteria:
- Moves outside 0..8 or 1..9 (input layer) are rejected.
- Occupied cell moves are rejected.
- Valid moves update board and toggle player.
- Unit tests cover valid/invalid/occupied cases.

## Task 5: Implement AI - Easy
Acceptance criteria:
- AI selects a legal move at random.
- Unit tests confirm AI never selects occupied cells.

## Task 6: Implement AI - Medium
Acceptance criteria:
- AI takes immediate winning move when available.
- AI blocks opponent immediate win when available.
- Otherwise selects a legal move.
- Unit tests cover win and block scenarios.

## Task 7: Implement AI - Hard (minimax)
Acceptance criteria:
- AI never loses when optimal play exists.
- Deterministic tie-break for equivalent moves.
- Unit tests confirm deterministic choice on a known board.

## Task 8: Implement input parsing and commands
Acceptance criteria:
- Parses move input 1-9 into board index.
- Recognizes help, quit/exit, restart/new commands.
- Invalid input returns a clear error result without crashing.
- Unit tests cover commands and invalid inputs.

## Task 9: Implement board renderer
Acceptance criteria:
- Board renders in consistent monospaced layout.
- Includes status line for current player and mode.
- No reliance on color for meaning.

## Task 10: Implement game controller and flow
Acceptance criteria:
- Startup flow prompts for mode, first player, difficulty as applicable.
- Turn loop handles human input and AI turns.
- End-of-game shows result and prompts replay.
- Quit and restart commands work from prompts and turn loop.

## Task 11: Wire up application entrypoint
Acceptance criteria:
- Program starts GameController from `Main`.
- App runs end-to-end from PowerShell 7 with `dotnet run`.

## Task 12: Manual test pass checklist
Acceptance criteria:
- Human vs Human: win, draw, invalid input handling.
- Human vs Computer: Easy/Medium/Hard behavior visible.
- Help, restart, quit commands verified.
