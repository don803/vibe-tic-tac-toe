namespace TicTacToe.Game;

public sealed class AiEngine
{
    private readonly Random _random;

    public AiEngine(Random? random = null)
    {
        _random = random ?? new Random();
    }

    public int GetMove(Board board, Player aiPlayer, Difficulty difficulty)
    {
        return difficulty switch
        {
            Difficulty.Easy => GetEasyMove(board),
            Difficulty.Medium => GetMediumMove(board, aiPlayer),
            Difficulty.Hard => GetHardMove(board, aiPlayer),
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, "Unknown difficulty.")
        };
    }

    private int GetEasyMove(Board board)
    {
        var empties = board.GetEmptyIndices();
        if (empties.Count == 0)
        {
            throw new InvalidOperationException("No legal moves available.");
        }

        var index = _random.Next(empties.Count);
        return empties[index];
    }

    private int GetMediumMove(Board board, Player aiPlayer)
    {
        var aiCell = aiPlayer.ToCellState();
        var opponentCell = aiPlayer == Player.X ? CellState.O : CellState.X;

        var winMove = FindWinningMove(board, aiCell);
        if (winMove.HasValue)
        {
            return winMove.Value;
        }

        var blockMove = FindWinningMove(board, opponentCell);
        if (blockMove.HasValue)
        {
            return blockMove.Value;
        }

        return GetEasyMove(board);
    }

    private int GetHardMove(Board board, Player aiPlayer)
    {
        var aiCell = aiPlayer.ToCellState();
        var opponentCell = aiPlayer == Player.X ? CellState.O : CellState.X;
        var bestScore = int.MinValue;
        var bestMove = -1;

        foreach (var move in board.GetEmptyIndices())
        {
            var next = board.Clone();
            next.SetCell(move, aiCell);
            var score = Minimax(next, false, aiCell, opponentCell, 1);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        if (bestMove < 0)
        {
            throw new InvalidOperationException("No legal moves available.");
        }

        return bestMove;
    }

    private static int Minimax(Board board, bool isMaximizing, CellState aiCell, CellState opponentCell, int depth)
    {
        var status = GameRules.EvaluateStatus(board);
        if (status != GameStatus.InProgress)
        {
            return ScoreTerminal(status, aiCell, depth);
        }

        if (isMaximizing)
        {
            var bestScore = int.MinValue;
            foreach (var move in board.GetEmptyIndices())
            {
                var next = board.Clone();
                next.SetCell(move, aiCell);
                var score = Minimax(next, false, aiCell, opponentCell, depth + 1);
                if (score > bestScore)
                {
                    bestScore = score;
                }
            }

            return bestScore;
        }

        var minScore = int.MaxValue;
        foreach (var move in board.GetEmptyIndices())
        {
            var next = board.Clone();
            next.SetCell(move, opponentCell);
            var score = Minimax(next, true, aiCell, opponentCell, depth + 1);
            if (score < minScore)
            {
                minScore = score;
            }
        }

        return minScore;
    }

    private static int ScoreTerminal(GameStatus status, CellState aiCell, int depth)
    {
        if (status == GameStatus.Draw)
        {
            return 0;
        }

        var aiWin = (status == GameStatus.XWins && aiCell == CellState.X)
            || (status == GameStatus.OWins && aiCell == CellState.O);

        return aiWin ? 10 - depth : depth - 10;
    }

    private static int? FindWinningMove(Board board, CellState cell)
    {
        int[][] lines =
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

        foreach (var line in lines)
        {
            var a = board.Cells[line[0]];
            var b = board.Cells[line[1]];
            var c = board.Cells[line[2]];

            if (a == cell && b == cell && c == CellState.Empty)
            {
                return line[2];
            }

            if (a == cell && b == CellState.Empty && c == cell)
            {
                return line[1];
            }

            if (a == CellState.Empty && b == cell && c == cell)
            {
                return line[0];
            }
        }

        return null;
    }
}
