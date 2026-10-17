using System;
using UnityEngine;
using System.Collections.Generic;

namespace BlockPuzzle.Core
{
    public class GridBoard
    {
        public const int DefaultSize = 8;
        private readonly bool[,] _filled;
        public int Size { get; }

        public GridBoard(int size = DefaultSize)
        {
            if (size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size), "Grid size must be positive");

            Size = size;
            _filled = new bool[size, size];
        }

        public GridBoard Copy()
        {
            var copy = new GridBoard(Size);
            Array.Copy(_filled, copy._filled, _filled.Length);
            return copy;
        }

        public bool IsInside(Vector2Int cell) =>
            cell.x >= 0 && cell.x < Size && cell.y >= 0 && cell.y < Size;

        public bool IsFilled(Vector2Int cell) => _filled[cell.x, cell.y];

        public bool CanPlace(IReadOnlyList<Vector2Int> cells, Vector2Int origin)
        {
            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = origin + cell;

                if (!IsInside(target) || IsFilled(target))
                    return false;
            }

            return true;
        }

        public bool CanPlaceAnywhere(IReadOnlyList<Vector2Int> cells)
        {
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    if (CanPlace(cells, new Vector2Int(x, y)))
                        return true;
                }
            }

            return false;
        }

        public bool TryFindBestPlacement(IReadOnlyList<Vector2Int> cells, out Vector2Int bestOrigin, out int bestCleared)
        {
            bestOrigin = Vector2Int.zero;
            bestCleared = -1;

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    var origin = new Vector2Int(x, y);

                    if (!CanPlace(cells, origin))
                        continue;

                    int cleared = CellsClearedBy(cells, origin).Count;

                    if (cleared > bestCleared)
                    {
                        bestCleared = cleared;
                        bestOrigin = origin;
                    }
                }
            }

            return bestCleared >= 0;
        }

        public bool TryPlace(IReadOnlyList<Vector2Int> cells, Vector2Int origin)
        {
            if (!CanPlace(cells, origin))
                return false;

            SetCells(cells, origin, true);
            return true;
        }

        public IReadOnlyList<Vector2Int> CellsClearedBy(IReadOnlyList<Vector2Int> cells, Vector2Int origin)
        {
            if (!CanPlace(cells, origin))
                return new List<Vector2Int>();

            SetCells(cells, origin, true);
            List<Vector2Int> cleared = FullLineCells(out _);
            SetCells(cells, origin, false);

            return cleared;
        }

        public IReadOnlyList<Vector2Int> ClearFullLines(out int lines)
        {
            List<Vector2Int> cleared = FullLineCells(out lines);

            foreach (Vector2Int cell in cleared)
                _filled[cell.x, cell.y] = false;

            return cleared;
        }

        public IReadOnlyList<Vector2Int> ClearFullestLines(int count)
        {
            var lines = new List<List<Vector2Int>>();

            for (int i = 0; i < Size; i++)
            {
                var row = new List<Vector2Int>();
                var column = new List<Vector2Int>();

                for (int j = 0; j < Size; j++)
                {
                    row.Add(new Vector2Int(j, i));
                    column.Add(new Vector2Int(i, j));
                }

                lines.Add(row);
                lines.Add(column);
            }

            lines.Sort((a, b) => FilledIn(b).CompareTo(FilledIn(a)));

            var cleared = new List<Vector2Int>();

            for (int l = 0; l < count && l < lines.Count; l++)
            {
                foreach (Vector2Int cell in lines[l])
                {
                    if (!IsFilled(cell))
                        continue;

                    _filled[cell.x, cell.y] = false;
                    cleared.Add(cell);
                }
            }

            return cleared;
        }

        private List<Vector2Int> FullLineCells(out int lines)
        {
            var fullRows = new List<int>();
            var fullColumns = new List<int>();

            for(int i = 0; i< Size; i++)
            {
                if (IsRowFull(i))
                    fullRows.Add(i);

                if (IsColumnFull(i))
                    fullColumns.Add(i);
            }

            lines = fullRows.Count + fullColumns.Count;
            var cells = new List<Vector2Int>();

            foreach(int y in fullRows)
            {
                for (int x = 0; x < Size; x++)
                    cells.Add(new Vector2Int(x, y));
            }

            foreach(int x in fullColumns)
            {
                for (int y = 0; y < Size; y++)
                {
                    if (!fullRows.Contains(y))
                        cells.Add(new Vector2Int(x, y));
                }
            }
            return cells;
        }

        private bool IsRowFull(int y)
        {
            for (int x = 0; x < Size; x++)
            {
                if (!_filled[x, y])
                    return false;
            }

            return true;
        }

        private bool IsColumnFull(int x)
        {
            for (int y = 0; y < Size; y++)
            {
                if (!_filled[x, y])
                    return false;
            }

            return true;
        }

        private int FilledIn(List<Vector2Int> line)
        {
            int count = 0;

            foreach (Vector2Int cell in line)
            {
                if (IsFilled(cell))
                    count++;
            }

            return count;
        }

        private void SetCells(IReadOnlyList<Vector2Int> cells, Vector2Int origin, bool filled)
        {
            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = origin + cell;
                _filled[target.x, target.y] = filled;
            }
        }

        public void Clear() => Array.Clear(_filled, 0, _filled.Length);
    }
}

