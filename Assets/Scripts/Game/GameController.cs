using BlockPuzzle.Core;
using BlockPuzzle.View;
using UnityEditor;
using UnityEngine;

namespace BlockPuzzle.Game
{
    public class GameController : MonoBehaviour
    {
        private const int ShapesPerTurn = 3;

        [SerializeField] private GridView gridView;
        [SerializeField] private TrayView trayView;
        [SerializeField] private ShapeData[] shapes;
        [SerializeField] private ScoreView scoreView;

        private GridBoard _grid;
        private int _shapesLeft;
        private Score _score;

        private void Start()
        {
            _grid = new GridBoard();
            gridView.Build(_grid);
            _score = new Score();
            scoreView.Show(_score.Value, _score.Combo);
            SpawnShapes();
        }

        private ShapeData[] PickRandomShapes()
        {
            var picked = new ShapeData[ShapesPerTurn];
            for (int i = 0; i < picked.Length; i++)
                picked[i] = shapes[Random.Range(0, shapes.Length)];
            return picked;
        }

        private void SpawnShapes()
        {
            var views = trayView.ShowShapes(PickRandomShapes());
            _shapesLeft = views.Count;

            foreach (ShapeView view in views)
            {
                view.Dragging += OnShapeDragging;
                view.Dropped += OnShapeDropped;
            }
        }

        private void OnShapeDragging(ShapeView view)
        {
            Vector2Int origin = gridView.WorldToCell(view.TopLeftCellCenter());

            if (_grid.CanPlace(view.Shape.Cells, origin))
                gridView.ShowPreview(view.Shape.Cells, origin, view.Shape.Color);
            else
                gridView.ClearPreview();
        }

        private void OnShapeDropped(ShapeView view)
        {
            gridView.ClearPreview();
            Vector2Int origin = gridView.WorldToCell(view.TopLeftCellCenter());

            if (_grid.TryPlace(view.Shape.Cells, origin))
            {
                gridView.FillCells(view.Shape.Cells, origin, view.Shape.Color);
                gridView.ClearCells(_grid.ClearFullLines(out int lines));
                _score.AddPlacement(view.Shape.Cells.Count, lines);
                scoreView.Show(_score.Value, _score.Combo);
                Destroy(view.gameObject);

                _shapesLeft--;
                if (_shapesLeft == 0)
                    SpawnShapes();
            }
            else
            {
                view.ReturnHome();
            }
        }
    }
}