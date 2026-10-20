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
            var views = new List<ShapeView>();
            int next = 0;

            foreach (RectTransform slot in slots)
            {
                if (slot.childCount > 0 || next == shapes.Count)
                    continue;

                ShapeView view = Instantiate(shapeViewPrefab, slot);
                view.Show(shapes[next]);
                views.Add(view);
                next++;
            }

            return views;
        }
    }
}