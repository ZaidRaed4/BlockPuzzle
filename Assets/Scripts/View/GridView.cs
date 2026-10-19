using BlockPuzzle.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class GridView : MonoBehaviour
    {
        [SerializeField] private Image cellPrefab;
        [SerializeField] private float cellSize = 110f;
        [SerializeField] private float spacing = 8f;
        [SerializeField] private Sprite emptySprite;
        [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.15f);
        [SerializeField] private float previewAlpha = 0.5f;
        [SerializeField] private Color glowDimColor = new Color(0.6f, 0.6f, 0.6f, 1f);
        [SerializeField] private float glowSpeed = 8f;
        [SerializeField] private float clearDuration = 0.3f;
        [SerializeField] private float clearStagger = 0.03f;
        [SerializeField] private AnimationCurve clearScale = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private Image[,] _cells;
        private readonly List<Vector2Int> _previewCells = new List<Vector2Int>();
        private readonly Dictionary<Vector2Int, Sprite> _highlightedCells = new Dictionary<Vector2Int, Sprite>();
        private readonly List<Vector2Int> _glowCells = new List<Vector2Int>();

        private void LateUpdate()
        {
            if (_glowCells.Count == 0)
                return;

            float t = (Mathf.Sin(Time.time * glowSpeed) + 1f) / 2f;
            Color color = Color.Lerp(glowDimColor, Color.white, t);

            foreach (Vector2Int cell in _glowCells)
                _cells[cell.x, cell.y].color = color;
        }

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
                    SetEmpty(cell);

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

        public Vector3 CellsCenter(IReadOnlyList<Vector2Int> cells, Vector2Int origin)
        {
            Vector3 sum = Vector3.zero;

            foreach (Vector2Int cell in cells)
            {
                RectTransform rect = _cells[origin.x + cell.x, origin.y + cell.y].rectTransform;
                sum += rect.TransformPoint(rect.rect.center);
            }

            return sum / cells.Count;
        }

        public void ShowPreview(IReadOnlyList<Vector2Int> cells, Vector2Int origin, Sprite sprite, IReadOnlyList<Vector2Int> clearCells)
        {
            ClearPreview();

            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = origin + cell;
                SetBlock(_cells[target.x, target.y], sprite, previewAlpha);
                _previewCells.Add(target);
            }

            foreach(Vector2Int cell in clearCells)
            {
                Image image = _cells[cell.x, cell.y];

                if (!_previewCells.Contains(cell))
                    _highlightedCells[cell] = image.sprite;

                SetBlock(image, sprite, 1f);
                _glowCells.Add(cell);
            }
        }

        public void ClearPreview()
        {
            foreach (Vector2Int cell in _previewCells)
                SetEmpty(_cells[cell.x, cell.y]);

            foreach (KeyValuePair<Vector2Int, Sprite> pair in _highlightedCells)
                SetBlock(_cells[pair.Key.x, pair.Key.y], pair.Value, 1f);

            _previewCells.Clear();
            _highlightedCells.Clear();
            _glowCells.Clear();
        }

        public void FillCells(IReadOnlyList<Vector2Int> cells, Vector2Int origin, Sprite sprite)
        {
            foreach (Vector2Int cell in cells)
            {
                Vector2Int target = origin + cell;
                SetBlock(_cells[target.x, target.y], sprite, 1f);
            }
        }

        public void ClearCells(IReadOnlyList<Vector2Int> cells, Vector2Int from)
        {
            foreach (Vector2Int cell in cells)
            {
                Image image = _cells[cell.x, cell.y];
                int distance = Mathf.Abs(cell.x - from.x) + Mathf.Abs(cell.y - from.y);
                StartCoroutine(PlayClearEffect(CreateClearEffect(image), distance * clearStagger));
                SetEmpty(image);
            }
        }

        private Image CreateClearEffect(Image cell)
        {
            Image effect = Instantiate(cell, transform);
            effect.name = "ClearEffect";

            RectTransform rect = effect.rectTransform;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition += new Vector2(cellSize / 2f, -cellSize / 2f);

            return effect;
        }

        private IEnumerator PlayClearEffect(Image effect, float delay)
        {
            yield return new WaitForSeconds(delay);

            for (float time = 0f; time < clearDuration; time += Time.deltaTime)
            {
                float t = time / clearDuration;
                effect.rectTransform.localScale = Vector3.one * clearScale.Evaluate(t);
                effect.color = new Color(1f, 1f, 1f, 1f - t);
                yield return null;
            }

            Destroy(effect.gameObject);
        }

        public Sprite[,] GetSprites()
        {
            int size = _cells.GetLength(0);
            var sprites = new Sprite[size, size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                    sprites[x, y] = _cells[x, y].sprite;
            }

            return sprites;
        }

        public void SetSprites(Sprite[,] sprites)
        {
            ClearPreview();
            int size = _cells.GetLength(0);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (sprites[x, y] == emptySprite)
                        SetEmpty(_cells[x, y]);
                    else
                        SetBlock(_cells[x, y], sprites[x, y], 1f);
                }
            }
        }

        public void ClearAllCells()
        {
            foreach (Image cell in _cells)
                SetEmpty(cell);

            _previewCells.Clear();
            _highlightedCells.Clear();
            _glowCells.Clear();
        }

        private void SetBlock(Image cell, Sprite sprite, float alpha)
        {
            cell.sprite = sprite;
            cell.color = new Color(1f, 1f, 1f, alpha);
        }

        private void SetEmpty(Image cell)
        {
            cell.sprite = emptySprite;
            cell.color = emptyColor;
        }
    }
}

