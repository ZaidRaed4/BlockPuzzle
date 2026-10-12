using BlockPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class GridView : MonoBehaviour
    {
        [SerializeField] private Image cellPrefab;
        [SerializeField] private float cellSize = 110f;
        [SerializeField] private float spacing = 8f;
        [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.15f);

        private Image[,] _cells;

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
    }
}

