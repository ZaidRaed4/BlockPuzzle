using System.Collections.Generic;
using BlockPuzzle.Core;
using UnityEngine;

namespace BlockPuzzle.View
{
    public class TrayView : MonoBehaviour
    {
        [SerializeField] private RectTransform[] slots;
        [SerializeField] private ShapeView shapeViewPrefab;

        public IReadOnlyList<ShapeView> ShowShapes(IReadOnlyList<ShapeData> shapes)
        {
            int count = Mathf.Min(slots.Length, shapes.Count);
            var views = new List<ShapeView>();
            for (int i = 0; i < count; i++)
            {
                ShapeView view = Instantiate(shapeViewPrefab, slots[i]);
                view.Show(shapes[i]);
                views.Add(view);
            }
            return (views);
        }
    }
}