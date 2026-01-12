namespace TicTacToe.Game;

public enum InputKind
{
    Move,
    Help,
    Quit,
    Restart,
    Invalid
}

public readonly record struct InputResult(InputKind Kind, int? MoveIndex, string? Error);

public static class InputParser
{
    public static InputResult Parse(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new InputResult(InputKind.Invalid, null, "Input cannot be empty.");
        }

        var trimmed = input.Trim();
        var command = trimmed.ToLowerInvariant();

        switch (command)
        {
            case "help":
            case "?":
                return new InputResult(InputKind.Help, null, null);
            case "quit":
            case "exit":
                return new InputResult(InputKind.Quit, null, null);
            case "restart":
            case "new":
                return new InputResult(InputKind.Restart, null, null);
        }

        if (int.TryParse(trimmed, out var position))
        {
            if (position >= 1 && position <= 9)
            {
                return new InputResult(InputKind.Move, position - 1, null);
            }

            return new InputResult(InputKind.Invalid, null, "Move must be between 1 and 9.");
        }

        return new InputResult(InputKind.Invalid, null, "Unrecognized input.");
    }
}
