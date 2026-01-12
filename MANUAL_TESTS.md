# Manual Test Checklist

## Human vs Human
- Win by row (e.g., X wins on top row).
- Win by column (e.g., O wins on middle column).
- Win by diagonal.
- Draw with full board and no winner.
- Invalid input (empty, letters, out-of-range) re-prompts without crashing.

## Human vs Computer
- Easy: AI makes a legal move.
- Medium: AI takes winning move when available.
- Medium: AI blocks immediate opponent win.
- Hard: AI never loses (try to force a win; result should be draw or AI win).

## Commands
- `help` or `?` shows help text.
- `restart` or `new` restarts the game with the same settings.
- `quit` or `exit` exits cleanly.
