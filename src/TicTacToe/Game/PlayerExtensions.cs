namespace TicTacToe.Game;

public static class PlayerExtensions
{
    public static CellState ToCellState(this Player player)
    {
        return player == Player.X ? CellState.X : CellState.O;
    }
}
