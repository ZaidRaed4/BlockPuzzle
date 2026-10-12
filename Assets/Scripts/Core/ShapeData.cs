using System.Collections.Generic;
using UnityEngine;


namespace BlockPuzzle.Core
{
    [CreateAssetMenu(fileName = "Shape", menuName = "Block Puzzle/Shape")]
    public class ShapeData : ScriptableObject
    {
        [SerializeField, TextArea(3, 6)] private string pattern = "X";
        [SerializeField] private Color color = Color.white;

        private readonly List<Vector2Int> _cells = new List<Vector2Int>();

        public IReadOnlyList<Vector2Int> Cells => _cells;
        public Color Color => color;
        public int Width { get; private set; }
        public int Height { get; private set; }

        private void OnEnable()
        {
            Parse();
        }
        private void OnValidate()
        {
            Parse();
        }

        private void Parse()
        {
            _cells.Clear();
            Width = 0;
            Height = 0;

            string[] rows = pattern.Split('\n');
            for (int y = 0; y < rows.Length; y++)
            {
                string row = rows[y].TrimEnd('\r');
                for (int x = 0; x < row.Length; x++)
                {
                    if (row[x] != 'X')
                        continue;

                    _cells.Add(new Vector2Int(x, y));
                    Width = Mathf.Max(Width, x + 1);
                    Height = Mathf.Max(Height, y + 1);
                }
            }
        }
    }
}

