using BlockPuzzle.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

namespace BlockPuzzle.View
{
    public class ShapeView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Image blockPrefab;
        [SerializeField] private Sprite[] blockSprites;
        [SerializeField] private float blockSize = 60f;
        [SerializeField] private float spacing = 4f;
        [SerializeField] private float dragScale = 2f;
        [SerializeField] private Vector2 dragOffset = new Vector2(0f, 200f);
        [SerializeField] private float dragSpeed = 1.3f;


        private RectTransform _rect;
        private Canvas _canvas;
        private Transform _home;
        private Vector2 _pressPoint;


        public ShapeData Shape { get; private set; }
        public Sprite BlockSprite { get; private set; }
        public event Action<ShapeView> Dragging;
        public event Action<ShapeView> Dropped;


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
            BlockSprite = blockSprites[UnityEngine.Random.Range(0, blockSprites.Length)];

            float step = blockSize + spacing;
            var rect = (RectTransform)transform;
            rect.sizeDelta = new Vector2(shape.Width * step - spacing, shape.Height * step - spacing);

            Vector2 topLeft = new Vector2(0f, 1f);

            foreach (Vector2Int cell in shape.Cells)
            {   
                Image block = Instantiate(blockPrefab, rect);
                block.sprite = BlockSprite;

                RectTransform blockRect = block.rectTransform;
                blockRect.anchorMin = topLeft;
                blockRect.anchorMax = topLeft;
                blockRect.pivot = topLeft;
                blockRect.sizeDelta = new Vector2(blockSize, blockSize);
                blockRect.anchoredPosition = new Vector2(cell.x * step, -cell.y * step);
            }
        }


        public void OnPointerDown(PointerEventData eventData)
        {
            _home = _rect.parent;
            _rect.SetParent(_canvas.transform);
            _rect.localScale = Vector3.one * dragScale;
            _pressPoint = ScreenToCanvas(eventData);
            _rect.anchoredPosition = _pressPoint + dragOffset;
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 moved = ScreenToCanvas(eventData) - _pressPoint;
            _rect.anchoredPosition = _pressPoint + dragOffset + moved * dragSpeed;
            Dragging?.Invoke(this);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!eventData.dragging)
                ReturnHome();
        }
        public void OnEndDrag(PointerEventData eventData)
        {
            Dropped?.Invoke(this);
        }

        public void ReturnHome()
        {
            _rect.SetParent(_home);
            _rect.anchoredPosition = Vector2.zero;
            _rect.localScale = Vector3.one;
        }

        public Vector3 TopLeftCellCenter()
        {
            Rect area = _rect.rect;
            Vector2 center = new Vector2(area.xMin + blockSize / 2f, area.yMax - blockSize / 2f);
            return _rect.TransformPoint(center);
        }

        private Vector2 ScreenToCanvas(PointerEventData eventData)
        {
            var canvasRect = (RectTransform)_canvas.transform;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, eventData.position, eventData.pressEventCamera, out Vector2 point);

            return point;
        }

    }
}