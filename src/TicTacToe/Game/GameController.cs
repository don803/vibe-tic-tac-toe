namespace TicTacToe.Game;

public sealed class GameController
{
    private readonly AiEngine _aiEngine = new();

    public void Run()
    {
        Console.WriteLine("Tic-Tac-Toe");
        Console.WriteLine("Type 'help' at any time for instructions.\n");

        while (true)
        {
            var mode = PromptForMode();
            if (!mode.HasValue)
            {
                return;
            }

            Difficulty? difficulty = null;
            Player startingPlayer;
            Player? humanPlayer = null;
            Player? aiPlayer = null;

            if (mode == GameMode.HumanVsComputer)
            {
                difficulty = PromptForDifficulty();
                if (!difficulty.HasValue)
                {
                    return;
                }

                startingPlayer = PromptForStartingPlayer();
                if (!PromptForHumanPlayer(out humanPlayer))
                {
                    return;
                }

                aiPlayer = humanPlayer == Player.X ? Player.O : Player.X;
            }
            else
            {
                startingPlayer = PromptForStartingPlayer();
            }

            var engine = new GameEngine(startingPlayer);

            while (true)
            {
                if (engine.State.Status != GameStatus.InProgress)
                {
                    Console.WriteLine(Renderer.RenderBoard(engine.State.Board));
                    Console.WriteLine(GetResultMessage(engine.State.Status));
                    if (!PromptForReplay())
                    {
                        return;
                    }

                    engine = new GameEngine(startingPlayer);
                    continue;
                }

                Console.WriteLine(Renderer.RenderStatus(mode.Value, engine.State.CurrentPlayer, difficulty));
                Console.WriteLine(Renderer.RenderBoard(engine.State.Board));

                if (mode == GameMode.HumanVsComputer && engine.State.CurrentPlayer == aiPlayer)
                {
                    var move = _aiEngine.GetMove(engine.State.Board, aiPlayer.Value, difficulty!.Value);
                    engine.TryApplyMove(move, out _);
                    Console.WriteLine($"Computer chose {move + 1}.");
                    continue;
                }

                Console.Write("Enter move (1-9) or command: ");
                var input = Console.ReadLine();
                var result = InputParser.Parse(input);

                if (HandleCommand(result))
                {
                    if (result.Kind == InputKind.Restart)
                    {
                        engine = new GameEngine(startingPlayer);
                    }

                    if (result.Kind == InputKind.Quit)
                    {
                        return;
                    }

                    continue;
                }

                if (result.Kind == InputKind.Move)
                {
                    if (!engine.TryApplyMove(result.MoveIndex!.Value, out var error))
                    {
                        Console.WriteLine(error);
                    }

                    continue;
                }

                Console.WriteLine(result.Error);
            }
        }
    }

    private static GameMode? PromptForMode()
    {
        while (true)
        {
            Console.Write("Choose mode: [1] Human vs Human, [2] Human vs Computer (or 'quit'): ");
            var input = Console.ReadLine();
            if (string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (string.Equals(input, "help", StringComparison.OrdinalIgnoreCase) || input == "?")
            {
                ShowHelp();
                continue;
            }

            if (input == "1")
            {
                return GameMode.HumanVsHuman;
            }

            if (input == "2")
            {
                return GameMode.HumanVsComputer;
            }

            Console.WriteLine("Please enter 1 or 2.");
        }
    }

    private static Difficulty? PromptForDifficulty()
    {
        while (true)
        {
            Console.Write("Choose difficulty: [1] Easy, [2] Medium, [3] Hard (or 'quit'): ");
            var input = Console.ReadLine();
            if (string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (string.Equals(input, "help", StringComparison.OrdinalIgnoreCase) || input == "?")
            {
                ShowHelp();
                continue;
            }

            switch (input)
            {
                case "1":
                    return Difficulty.Easy;
                case "2":
                    return Difficulty.Medium;
                case "3":
                    return Difficulty.Hard;
                default:
                    Console.WriteLine("Please enter 1, 2, or 3.");
                    break;
            }
        }
    }

    private static Player PromptForStartingPlayer()
    {
        while (true)
        {
            Console.Write("Who goes first? (X/O): ");
            var raw = Console.ReadLine();
            if (string.Equals(raw, "help", StringComparison.OrdinalIgnoreCase) || raw == "?")
            {
                ShowHelp();
                continue;
            }

            var input = raw?.Trim().ToUpperInvariant();
            if (input == "X")
            {
                return Player.X;
            }

            if (input == "O")
            {
                return Player.O;
            }

            Console.WriteLine("Please enter X or O.");
        }
    }

    private static bool PromptForHumanPlayer(out Player? humanPlayer)
    {
        while (true)
        {
            Console.Write("Choose your marker (X/O) (or 'quit'): ");
            var input = Console.ReadLine();
            if (string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
            {
                humanPlayer = null;
                return false;
            }

            if (string.Equals(input, "help", StringComparison.OrdinalIgnoreCase) || input == "?")
            {
                ShowHelp();
                continue;
            }

            var value = input?.Trim().ToUpperInvariant();
            if (value == "X")
            {
                humanPlayer = Player.X;
                return true;
            }

            if (value == "O")
            {
                humanPlayer = Player.O;
                return true;
            }

            Console.WriteLine("Please enter X or O.");
        }
    }

    private static bool HandleCommand(InputResult result)
    {
        switch (result.Kind)
        {
            case InputKind.Help:
                ShowHelp();
                return true;
            case InputKind.Restart:
                Console.WriteLine("Restarting game...");
                return true;
            case InputKind.Quit:
                Console.WriteLine("Goodbye!");
                return true;
            default:
                return false;
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("- Enter a number 1-9 to place your mark.");
        Console.WriteLine("- help or ? to show this help.");
        Console.WriteLine("- restart or new to start over.");
        Console.WriteLine("- quit or exit to quit the game.");
    }

    private static bool PromptForReplay()
    {
        while (true)
        {
            Console.Write("Play again with the same settings? (y/n): ");
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input == "y")
            {
                return true;
            }

            if (input == "n")
            {
                return false;
            }

            Console.WriteLine("Please enter y or n.");
        }
    }

    private static string GetResultMessage(GameStatus status)
    {
        return status switch
        {
            GameStatus.XWins => "X wins!",
            GameStatus.OWins => "O wins!",
            GameStatus.Draw => "It's a draw!",
            _ => string.Empty
        };
    }
}
