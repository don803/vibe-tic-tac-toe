# Design Plan: Tic-Tac-Toe (C# / PowerShell 7)

## Overview and architecture
- Single .NET 8+ console app with two primary layers: Game Engine (pure logic) and Terminal UI (input/output).
- Game Engine exposes state transitions and validation; Terminal UI orchestrates prompts and rendering.
- AI is part of the engine layer so it can be unit-tested without console dependencies.

## Core components and responsibilities
- GameEngine
  - Holds board state, current player, and game status.
  - Validates moves, applies moves, detects win/draw.
  - Exposes legal moves list for AI.
- AiEngine
  - Selects a move given board state, player, and difficulty.
  - Implements Easy (random), Medium (win/block), Hard (minimax).
  - Uses deterministic tie-break ordering.
- InputParser
  - Parses user input into commands or moves.
  - Normalizes input and handles aliases (help, quit, restart).
- Renderer
  - Renders the board and status text for PowerShell 7.
  - Produces static instructions and help content.
- GameController
  - Coordinates startup flow, turn loop, and end-of-game prompts.
  - Manages mode selection and difficulty selection.

## Data structures and state model
- Board: fixed-size array of 9 cells (0..8), values: Empty, X, O.
- Player: enum { X, O } with helper to toggle.
- GameMode: enum { HumanVsHuman, HumanVsComputer }.
- Difficulty: enum { Easy, Medium, Hard }.
- GameStatus: enum { InProgress, XWins, OWins, Draw }.
- Move: struct with index (0..8).
- Deterministic move ordering for AI: [0,1,2,3,4,5,6,7,8] (top-left to bottom-right).

## Game flow and state transitions
- Startup
  - Show title and brief instructions.
  - Choose game mode.
  - Choose first player.
  - If HumanVsComputer, choose difficulty.
- Turn loop
  - Render board and prompt active player.
  - Read input, parse as command or move.
  - If command: handle help/quit/restart.
  - If move: validate, apply, then check for win/draw.
  - Toggle player if game continues.
- End
  - Render final board.
  - Announce result.
  - Prompt for replay (yes/no) and reset state on yes.

## Input parsing and command handling
- Primary move input format: positions 1-9 mapped left-to-right, top-to-bottom.
  - Mapping: 1 2 3 / 4 5 6 / 7 8 9.
- Accept aliases:
  - `help` or `?` shows usage.
  - `quit` or `exit` ends the program.
  - `restart` or `new` resets current game.
- Parsing rules:
  - Trim input; case-insensitive for commands.
  - Single integer 1-9 accepted as move.
  - Any other input is invalid and triggers a reprompt.

## Rendering strategy for PowerShell 7 terminal
- Use a fixed monospaced board with separators, e.g.:
  - " X | O | X "
  - "---+---+---"
- Include a header line with current mode and player.
- Avoid full-screen clearing; optionally clear once at turn start if specified.
- Provide readable, short prompts and consistent error messages.

## AI design (Easy/Medium/Hard)
- Easy: choose a random move from legal moves.
- Medium:
  - If AI can win in one move, take it.
  - Else if opponent can win next move, block.
  - Else choose random legal move.
- Hard:
  - Minimax with terminal evaluation: win = +1, loss = -1, draw = 0.
  - Depth preferred to win faster or lose later; use score = base +/- depth.
  - Deterministic tie-break uses fixed move ordering.

## Win/draw detection logic
- Predefined winning lines by index:
  - Rows: (0,1,2), (3,4,5), (6,7,8)
  - Cols: (0,3,6), (1,4,7), (2,5,8)
  - Diags: (0,4,8), (2,4,6)
- After each move:
  - Check winning lines for current player.
  - If no win and no empty cells, status = Draw.

## Error handling and edge cases
- Invalid input: show error message and re-prompt without changing state.
- Occupied cell: show error and re-prompt.
- Early exit: `quit/exit` ends cleanly from any prompt.
- Restart: resets board, status, and current player as selected.
- Replay: ensure clean state reset, including AI difficulty and mode if required.

## Testing considerations
- Unit tests for:
  - Win detection across all lines.
  - Draw detection when board is full.
  - Move validation (range, occupancy).
  - Input parsing for commands and moves.
  - AI move selection:
    - Easy picks legal moves.
    - Medium wins or blocks when possible.
    - Hard never loses and is deterministic.
- Integration tests (manual):
  - Full game flow for both modes.
  - Help/restart/quit behavior at prompts.
