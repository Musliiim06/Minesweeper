using Minesweeper.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Minesweeper.Models
{
    public class GameBoard
    {
        public int Size { get; }
        public int MinesCount { get; }
        public Cell[,] Cells { get; }

        public bool IsGameOver { get; private set; }
        public bool IsWin { get; private set; }

        private readonly Random _random = new Random();

        public event Action<Cell>? CellRevealed;
        public event Action<Cell>? MineExploded;
        public event Action? GameWon;

        public GameBoard(int size, int mines)
        {
            if (size < 5 || size > 30)
                throw new InvalidBoardSizeException(size);

            if (mines >= size * size)
                throw new TooManyMinesException(mines, size * size - 1);

            Size = size;
            MinesCount = mines;
            Cells = new Cell[size, size];

            Initialize();
        }

        private void Initialize()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    Cells[r, c] = new Cell(r, c);

            PlaceMines();
            CalculateAdjacentMines();
        }

        private void PlaceMines()
        {
            var positions = Enumerable
                .Range(0, Size)
                .SelectMany(r => Enumerable.Range(0, Size).Select(c => (r, c)))
                .OrderBy(_ => _random.Next())
                .Take(MinesCount);

            foreach (var (r, c) in positions)
                Cells[r, c].HasMine = true;
        }

        private void CalculateAdjacentMines()
        {
            int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

            foreach (var cell in AllCells())
            {
                if (cell.HasMine)
                {
                    cell.AdjacentMines = -1;
                    continue;
                }

                int count = 0;

                for (int k = 0; k < 8; k++)
                {
                    int nr = cell.Row + dr[k];
                    int nc = cell.Col + dc[k];

                    if (IsInside(nr, nc) && Cells[nr, nc].HasMine)
                        count++;
                }

                cell.AdjacentMines = count;
            }
        }

        private bool IsInside(int r, int c) =>
            r >= 0 && r < Size && c >= 0 && c < Size;

        public IEnumerable<Cell> AllCells()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    yield return Cells[r, c];
        }

        public void RevealCell(int row, int col)
        {
            if (!IsInside(row, col) || IsGameOver)
                return;

            var cell = Cells[row, col];

            if (cell.IsRevealed || cell.IsFlagged)
                return;

            cell.IsRevealed = true;
            CellRevealed?.Invoke(cell);

            if (cell.HasMine)
            {
                IsGameOver = true;
                IsWin = false;
                MineExploded?.Invoke(cell);
                return;
            }

            if (cell.AdjacentMines == 0)
                RevealEmptyNeighbors(row, col);

            CheckWin();
        }

        private void RevealEmptyNeighbors(int row, int col)
        {
            var stack = new Stack<Cell>();
            stack.Push(Cells[row, col]);

            while (stack.Count > 0)
            {
                var cell = stack.Pop();

                foreach (var neighbor in GetNeighbors(cell))
                {
                    if (!neighbor.IsRevealed && !neighbor.IsFlagged && !neighbor.HasMine)
                    {
                        neighbor.IsRevealed = true;
                        CellRevealed?.Invoke(neighbor);

                        if (neighbor.AdjacentMines == 0)
                            stack.Push(neighbor);
                    }
                }
            }
        }

        private IEnumerable<Cell> GetNeighbors(Cell cell)
        {
            int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int k = 0; k < 8; k++)
            {
                int nr = cell.Row + dr[k];
                int nc = cell.Col + dc[k];

                if (IsInside(nr, nc))
                    yield return Cells[nr, nc];
            }
        }

        private void CheckWin()
        {
            if (AllCells().Any(c => !c.HasMine && !c.IsRevealed))
                return;

            IsGameOver = true;
            IsWin = true;
            GameWon?.Invoke();
        }

        public void ToggleFlag(int row, int col)
        {
            if (!IsInside(row, col) || IsGameOver)
                return;

            var cell = Cells[row, col];

            if (!cell.IsRevealed)
                cell.IsFlagged = !cell.IsFlagged;
        }


    }
}
