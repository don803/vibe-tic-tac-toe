namespace TicTacToe.Game;

public enum Player
{
    X,
    O
}

public enum GameMode
{
    HumanVsHuman,
    HumanVsComputer
}

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public enum GameStatus
{
    InProgress,
    XWins,
    OWins,
    Draw
}

public enum CellState
{
    Empty,
    X,
    O
}
