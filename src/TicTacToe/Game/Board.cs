using System;
using System.Collections.Generic;

namespace TicTacToe.Game;

public sealed class Board
{
    private readonly CellState[] _cells;

    public Board()
    {
        _cells = new CellState[9];
        Array.Fill(_cells, CellState.Empty);
    }

    public IReadOnlyList<CellState> Cells => _cells;

    public bool IsFull => Array.TrueForAll(_cells, cell => cell != CellState.Empty);

    public List<int> GetEmptyIndices()
    {
        var empties = new List<int>();
        for (var i = 0; i < _cells.Length; i++)
        {
            if (_cells[i] == CellState.Empty)
            {
                empties.Add(i);
            }
        }

        return empties;
    }

    public Board Clone()
    {
        var clone = new Board();
        for (var i = 0; i < _cells.Length; i++)
        {
            clone.SetCell(i, _cells[i]);
        }

        return clone;
    }

    public void SetCell(int index, CellState value)
    {
        if (index < 0 || index >= _cells.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 0 and 8.");
        }

        _cells[index] = value;
    }
}
