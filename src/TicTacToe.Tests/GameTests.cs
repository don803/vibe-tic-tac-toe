using System.Collections.Generic;
using System.Linq;
using TicTacToe.Game;
using Xunit;

namespace TicTacToe.Tests;

public sealed class GameTests
{
    [Fact]
    public void InitialState_IsInProgress_WithEmptyBoard()
    {
        var state = new GameState(Player.X);

        Assert.Equal(GameStatus.InProgress, state.Status);
        Assert.All(state.Board.Cells, cell => Assert.Equal(CellState.Empty, cell));
    }

    [Fact]
    public void WinDetection_FindsAllWinningLines()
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
            var boardX = CreateBoardWith(
                (line[0], CellState.X),
                (line[1], CellState.X),
                (line[2], CellState.X));
            Assert.Equal(GameStatus.XWins, GameRules.EvaluateStatus(boardX));

            var boardO = CreateBoardWith(
                (line[0], CellState.O),
                (line[1], CellState.O),
                (line[2], CellState.O));
            Assert.Equal(GameStatus.OWins, GameRules.EvaluateStatus(boardO));
        }
    }

    [Fact]
    public void DrawDetection_FindsFullBoardWithoutWinner()
    {
        var board = CreateBoardWith(
            (0, CellState.X), (1, CellState.O), (2, CellState.X),
            (3, CellState.X), (4, CellState.O), (5, CellState.O),
            (6, CellState.O), (7, CellState.X), (8, CellState.X));

        Assert.Equal(GameStatus.Draw, GameRules.EvaluateStatus(board));
    }

    [Fact]
    public void MoveValidation_RejectsInvalidMoves()
    {
        var engine = new GameEngine(Player.X);

        Assert.False(engine.TryApplyMove(-1, out _));
        Assert.False(engine.TryApplyMove(9, out _));
        Assert.Equal(Player.X, engine.State.CurrentPlayer);

        Assert.True(engine.TryApplyMove(0, out _));
        Assert.Equal(CellState.X, engine.State.Board.Cells[0]);
        Assert.Equal(Player.O, engine.State.CurrentPlayer);

        Assert.False(engine.TryApplyMove(0, out _));
        Assert.Equal(Player.O, engine.State.CurrentPlayer);
    }

    [Fact]
    public void AiEasy_ChoosesEmptyCell()
    {
        var board = new Board();
        board.SetCell(0, CellState.X);
        board.SetCell(4, CellState.O);

        var ai = new AiEngine(new System.Random(1));
        var move = ai.GetMove(board, Player.O, Difficulty.Easy);

        Assert.Equal(CellState.Empty, board.Cells[move]);
    }

    [Fact]
    public void AiMedium_WinsOrBlocks()
    {
        var ai = new AiEngine(new System.Random(2));

        var boardWin = new Board();
        boardWin.SetCell(0, CellState.X);
        boardWin.SetCell(1, CellState.X);
        boardWin.SetCell(4, CellState.O);
        var winMove = ai.GetMove(boardWin, Player.X, Difficulty.Medium);
        Assert.Equal(2, winMove);

        var boardBlock = new Board();
        boardBlock.SetCell(3, CellState.X);
        boardBlock.SetCell(4, CellState.X);
        boardBlock.SetCell(0, CellState.O);
        var blockMove = ai.GetMove(boardBlock, Player.O, Difficulty.Medium);
        Assert.Equal(5, blockMove);
    }

    [Fact]
    public void AiHard_IsDeterministicAndWinsWhenPossible()
    {
        var ai = new AiEngine(new System.Random(3));

        var emptyBoard = new Board();
        var openingMove = ai.GetMove(emptyBoard, Player.X, Difficulty.Hard);
        Assert.Equal(0, openingMove);

        var boardWin = new Board();
        boardWin.SetCell(0, CellState.X);
        boardWin.SetCell(1, CellState.X);
        boardWin.SetCell(4, CellState.O);
        var winMove = ai.GetMove(boardWin, Player.X, Difficulty.Hard);
        Assert.Equal(2, winMove);
    }

    [Fact]
    public void InputParser_HandlesCommandsAndMoves()
    {
        var move = InputParser.Parse("5");
        Assert.Equal(InputKind.Move, move.Kind);
        Assert.Equal(4, move.MoveIndex);

        Assert.Equal(InputKind.Help, InputParser.Parse("help").Kind);
        Assert.Equal(InputKind.Help, InputParser.Parse("?").Kind);
        Assert.Equal(InputKind.Quit, InputParser.Parse("quit").Kind);
        Assert.Equal(InputKind.Quit, InputParser.Parse("exit").Kind);
        Assert.Equal(InputKind.Restart, InputParser.Parse("restart").Kind);
        Assert.Equal(InputKind.Restart, InputParser.Parse("new").Kind);

        Assert.Equal(InputKind.Invalid, InputParser.Parse("10").Kind);
        Assert.Equal(InputKind.Invalid, InputParser.Parse("abc").Kind);
        Assert.Equal(InputKind.Invalid, InputParser.Parse(" ").Kind);
    }

    private static Board CreateBoardWith(params (int index, CellState state)[] moves)
    {
        var board = new Board();
        foreach (var move in moves)
        {
            board.SetCell(move.index, move.state);
        }

        return board;
    }
}
