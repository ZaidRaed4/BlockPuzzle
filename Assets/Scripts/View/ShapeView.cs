using BlockPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class ShapeView : MonoBehaviour
    {
        [SerializeField] private Image blockPrefab;
        [SerializeField] private float blockSize = 60f;
        [SerializeField] private float spacing = 4f;


        public ShapeData Shape { get; private set; }

        public void Show(ShapeData shape)
        {
            Shape = shape;
            float step = blockSize + spacing;

            var rect = (RectTransform)transform;
            rect.sizeDelta = new Vector2(shape.Width * step - spacing, shape.Height * step - spacing);

            Vector2 topLeft = new Vector2(0f, 1f);

            foreach (Vector2Int cell in shape.Cells)
            {
                Image block = Instantiate(blockPrefab, rect);
                block.color = shape.Color;

                RectTransform blockRect = block.rectTransform;
                blockRect.anchorMin = topLeft;
                blockRect.anchorMax = topLeft;
                blockRect.pivot = topLeft;
                blockRect.sizeDelta = new Vector2(blockSize, blockSize);
                blockRect.anchoredPosition = new Vector2(cell.x * step, -cell.y * step);
            }
        }

    }
}