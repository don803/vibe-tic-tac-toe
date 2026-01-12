namespace TicTacToe.Game;

public sealed class GameEngine
{
    public GameEngine(Player startingPlayer)
    {
        State = new GameState(startingPlayer);
    }

    public GameState State { get; }

    public bool TryApplyMove(int index, out string error)
    {
        error = string.Empty;

        if (State.Status != GameStatus.InProgress)
        {
            error = "Game is already complete.";
            return false;
        }

        if (index < 0 || index > 8)
        {
            error = "Move must be between 1 and 9.";
            return false;
        }

        if (State.Board.Cells[index] != CellState.Empty)
        {
            error = "That square is already occupied.";
            return false;
        }

        State.Board.SetCell(index, State.CurrentPlayer.ToCellState());
        State.UpdateStatus(GameRules.EvaluateStatus(State.Board));

        if (State.Status == GameStatus.InProgress)
        {
            State.TogglePlayer();
        }

        return true;
    }
}
