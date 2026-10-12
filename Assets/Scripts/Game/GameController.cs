using BlockPuzzle.Core;
using BlockPuzzle.View;
using UnityEngine;

namespace BlockPuzzle.Game
{
    public class GameController : MonoBehaviour
    {
        private const int ShapesPerTurn = 3;

        [SerializeField] private GridView gridView;
        [SerializeField] private TrayView trayView;
        [SerializeField] private ShapeData[] shapes;

        private GridBoard _grid;

        private void Start()
        {
            _grid = new GridBoard();
            gridView.Build(_grid);
            trayView.ShowShapes(PickRandomShapes());
        }

        private ShapeData[] PickRandomShapes()
        {
            var picked = new ShapeData[ShapesPerTurn];

            for (int i = 0; i < picked.Length; i++)
                picked[i] = shapes[Random.Range(0, shapes.Length)];

            return picked;
        }
    }
}