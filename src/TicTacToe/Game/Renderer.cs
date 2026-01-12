using System.Text;

namespace TicTacToe.Game;

public static class Renderer
{
    public static string RenderStatus(GameMode mode, Player currentPlayer, Difficulty? difficulty)
    {
        var modeText = mode == GameMode.HumanVsHuman ? "Human vs Human" : "Human vs Computer";
        var difficultyText = mode == GameMode.HumanVsComputer && difficulty.HasValue
            ? $" ({difficulty.Value})"
            : string.Empty;

        return $"Mode: {modeText}{difficultyText} | Turn: {currentPlayer}";
    }

    public static string RenderBoard(Board board)
    {
        var sb = new StringBuilder();
        for (var row = 0; row < 3; row++)
        {
            if (row > 0)
            {
                sb.AppendLine("---+---+---");
            }

            for (var col = 0; col < 3; col++)
            {
                var index = row * 3 + col;
                var cell = board.Cells[index];
                var glyph = cell == CellState.Empty ? " " : cell.ToString();

                sb.Append($" {glyph} ");
                if (col < 2)
                {
                    sb.Append("|");
                }
            }

            sb.AppendLine();
        }

        return sb.ToString().TrimEnd();
    }
}
