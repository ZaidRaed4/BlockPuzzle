using BlockPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace BlockPuzzle.View
{
    public class ShapeView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Image blockPrefab;
        [SerializeField] private float blockSize = 60f;
        [SerializeField] private float spacing = 4f;
        [SerializeField] private float dragScale = 2f;
        [SerializeField] private Vector2 dragOffset = new Vector2(0f, 200f);


        private RectTransform _rect;
        private Canvas _canvas;
        private Transform _home;


        public ShapeData Shape { get; private set; }


        private void Awake()
        {
            _rect = (RectTransform)transform;
        }

        private void Start()
        {
            _canvas = GetComponentInParent<Canvas>().rootCanvas;
        }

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

        public void OnBeginDrag(PointerEventData eventData)
        {
            _home = _rect.parent;
            _rect.SetParent(_canvas.transform);
            _rect.localScale = Vector3.one * dragScale;
            MoveTo(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            MoveTo(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            ReturnHome();
        }

        public void ReturnHome()
        {
            _rect.SetParent(_home);
            _rect.anchoredPosition = Vector2.zero;
            _rect.localScale = Vector3.one;
        }

        private void MoveTo(PointerEventData eventData)
        {
            var canvasRect = (RectTransform)_canvas.transform;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, eventData.position, eventData.pressEventCamera, out Vector2 point);

            _rect.anchoredPosition = point + dragOffset;
        }

    }
}