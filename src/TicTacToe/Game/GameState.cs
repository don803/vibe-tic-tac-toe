namespace TicTacToe.Game;

public sealed class GameState
{
    public GameState(Player currentPlayer)
    {
        Board = new Board();
        CurrentPlayer = currentPlayer;
        Status = GameStatus.InProgress;
    }

    public Board Board { get; }

    public Player CurrentPlayer { get; private set; }

    public GameStatus Status { get; private set; }

    public void TogglePlayer()
    {
        CurrentPlayer = CurrentPlayer == Player.X ? Player.O : Player.X;
    }

    public void UpdateStatus(GameStatus status)
    {
        Status = status;
    }
}
