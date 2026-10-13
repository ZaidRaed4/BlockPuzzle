using BlockPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace BlockPuzzle.View
{
    public class GridView : MonoBehaviour
    {
        [SerializeField] private Image cellPrefab;
        [SerializeField] private float cellSize = 110f;
        [SerializeField] private float spacing = 8f;
        [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.15f);
        [SerializeField] private float previewAlpha = 0.5f;

        private Image[,] _cells;
        private readonly List<Vector2Int> _previewCells = new List<Vector2Int>();

        public void Build(GridBoard grid)
        {
            int size = grid.Size;
            float step = cellSize + spacing;
            float total = size * cellSize + (size - 1) * spacing;

            var rect = (RectTransform)transform;
            rect.sizeDelta = new Vector2(total, total);

            Vector2 topLeft = new Vector2(0f, 1f);
            _cells = new Image[size, size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Image cell = Instantiate(cellPrefab, rect);
                    cell.name = $"Cell {x},{y}";
                    cell.color = emptyColor;

                    RectTransform cellRect = cell.rectTransform;
                    cellRect.anchorMin = topLeft;
                    cellRect.anchorMax = topLeft;
                    cellRect.pivot = topLeft;
                    cellRect.sizeDelta = new Vector2(cellSize, cellSize);
                    cellRect.anchoredPosition = new Vector2(x * step, -y * step);

                    _cells[x, y] = cell;
                }
            }
        }
        public Vector2Int WorldToCell(Vector3 worldPoint)
        {
            var rect = (RectTransform)transform;
            Vector2 local = rect.InverseTransformPoint(worldPoint);
            float step = cellSize + spacing;

            int x = Mathf.FloorToInt((local.x - rect.rect.xMin) / step);
            int y = Mathf.FloorToInt((rect.rect.yMax - local.y) / step);

            return new Vector2Int(x, y);
        }

        public void ShowPreview(IReadOnlyList<Vector2Int> cells, Vector2Int origin, Color color)
        {
            ClearPreview();

            Color shadow = color;
            shadow.a = previewAlpha;

            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = origin + cell;
                _cells[target.x, target.y].color = shadow;
                _previewCells.Add(target);
            }
        }

        public void ClearPreview()
        {
            foreach (Vector2Int cell in _previewCells)
                _cells[cell.x, cell.y].color = emptyColor;

            _previewCells.Clear();
        }

        public void FillCells(IReadOnlyList<Vector2Int> cells, Vector2Int origin, Color color)
        {
            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = origin + cell;
                _cells[target.x, target.y].color = color;
            }
        }

        public void ClearCells(IReadOnlyList<Vector2Int> cells)
        {
            foreach (Vector2Int cell in cells)
                _cells[cell.x, cell.y].color = emptyColor;
        }

        public void ClearAllCells()
        {
            foreach (Image cell in _cells)
                cell.color = emptyColor;

            _previewCells.Clear();
        }
    }
}

