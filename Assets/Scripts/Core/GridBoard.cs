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

        public bool TryPlace(IReadOnlyList<Vector2Int> cells, Vector2Int origin)
        {
            if (!CanPlace(cells, origin))
                return false;

            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = origin + cell;
                _filled[target.x, target.y] = true;
            }

            return true;
        }

        public void Clear() => Array.Clear(_filled, 0, _filled.Length);
    }
}

