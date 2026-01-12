namespace TicTacToe.Game;

public static class GameRules
{
    private static readonly int[][] WinningLines =
    {
        new[] { 0, 1, 2 },
        new[] { 3, 4, 5 },
        new[] { 6, 7, 8 },
        new[] { 0, 3, 6 },
        new[] { 1, 4, 7 },
        new[] { 2, 5, 8 },
        new[] { 0, 4, 8 },
        new[] { 2, 4, 6 }
    };

    public static GameStatus EvaluateStatus(Board board)
    {
        foreach (var line in WinningLines)
        {
            var first = board.Cells[line[0]];
            if (first == CellState.Empty)
            {
                continue;
            }

            if (board.Cells[line[1]] == first && board.Cells[line[2]] == first)
            {
                return first == CellState.X ? GameStatus.XWins : GameStatus.OWins;
            }
        }

        return board.IsFull ? GameStatus.Draw : GameStatus.InProgress;
    }
}
