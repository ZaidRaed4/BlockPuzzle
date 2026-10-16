using BlockPuzzle.Core;
using BlockPuzzle.View;
using UnityEngine;
using System.Collections.Generic;

namespace BlockPuzzle.Game
{
    public class GameController : MonoBehaviour
    {
        private const int ShapesPerTurn = 3;
        private const string HighScoreKey = "HighScore";
        private const string CoinsKey = "Coins";
        private const int StartCoins = 100;
        private const int CoinsPerLine = 5;
        private const int RerollPrice = 40;
        private const int HintPrice = 50;

        [SerializeField] private StartView startView;
        [SerializeField] private GridView gridView;
        [SerializeField] private TrayView trayView;
        [SerializeField] private ScoreView scoreView;
        [SerializeField] private GameOverView gameOverView;
        [SerializeField] private ShapeData[] shapes;
        [SerializeField] private SoundPlayer soundPlayer;
        [SerializeField] private SettingsView settingsView;
        [SerializeField] private PauseView pauseView;
        [SerializeField] private PowerUpButton rerollButton;
        [SerializeField] private PowerUpButton hintButton;

        private readonly List<ShapeView> _trayShapes = new List<ShapeView>();
        private GridBoard _grid;
        private Score _score;
        private int _highScore;
        private Bank _bank;

        private void Start()
        {
            _grid = new GridBoard();
            gridView.Build(_grid);
            
            _highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            scoreView.ShowHighScore(_highScore);
            
            _bank = new Bank(PlayerPrefs.GetInt(CoinsKey, StartCoins));
            scoreView.ShowCoins(_bank.Coins);
            
            rerollButton.ShowPrice(RerollPrice);
            rerollButton.Clicked += OnRerollClicked;
            
            hintButton.ShowPrice(HintPrice);
            hintButton.Clicked += OnHintClicked;

            startView.PlayClicked += StartGame;
            gameOverView.RestartClicked += StartGame;
            pauseView.RestartClicked += StartGame;

            startView.SettingsClicked += OnSettingsClicked;
            settingsView.SoundClicked += OnSoundClicked;
            pauseView.HomeClicked += GoHome;

            gameOverView.Hide();
            settingsView.Hide();
            startView.Show();
        }

        private void StartGame()
        {
            _grid.Clear();
            gridView.ClearAllCells();

            _score = new Score();
            scoreView.Show(_score.Value, _score.Combo);

            ClearTray();
            SpawnShapes();
            gameOverView.Hide();
            startView.Hide();
            pauseView.Hide();
        }

        private void ClearTray()
        {
            foreach (ShapeView view in _trayShapes)
                Destroy(view.gameObject);

            _trayShapes.Clear();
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
            foreach (ShapeView view in trayView.ShowShapes(PickRandomShapes()))
            {
                view.Dragging += OnShapeDragging;
                view.Dropped += OnShapeDropped;
                _trayShapes.Add(view);
            }
        }

        private bool AnyShapeFits()
        {
            foreach (ShapeView view in _trayShapes)
            {
                if (_grid.CanPlaceAnywhere(view.Shape.Cells))
                    return true;
            }

            return false;
        }

        private void OnShapeDragging(ShapeView view)
        {
            Vector2Int origin = gridView.WorldToCell(view.TopLeftCellCenter());

            if (_grid.CanPlace(view.Shape.Cells, origin))
            {
                IReadOnlyList<Vector2Int> clearCells = _grid.CellsClearedBy(view.Shape.Cells, origin);
                gridView.ShowPreview(view.Shape.Cells, origin, view.BlockSprite, clearCells);
            } 
            else
                gridView.ClearPreview();
        }

        private void OnShapeDropped(ShapeView view)
        {
            gridView.ClearPreview();
            Vector2Int origin = gridView.WorldToCell(view.TopLeftCellCenter());

            if (_grid.TryPlace(view.Shape.Cells, origin))
            {
                gridView.FillCells(view.Shape.Cells, origin, view.BlockSprite);
                soundPlayer.PlayPlace();
                gridView.ClearCells(_grid.ClearFullLines(out int lines), origin);
                _score.AddPlacement(view.Shape.Cells.Count, lines);
                scoreView.Show(_score.Value, _score.Combo);
                UpdateHighScore();

                if (lines > 0)
                {
                    _bank.Add(lines * CoinsPerLine);
                    UpdateCoins();
                }

                _trayShapes.Remove(view);
                Destroy(view.gameObject);

                if (_trayShapes.Count == 0)
                    SpawnShapes();

                if (!AnyShapeFits())
                    gameOverView.Show(_score.Value);
            }
            else
            {
                view.ReturnHome();
            }
        }

        private void OnSettingsClicked()
        {
            settingsView.Show(soundPlayer.SoundOn);
        }

        private void OnSoundClicked()
        {
            soundPlayer.SoundOn = !soundPlayer.SoundOn;
            settingsView.ShowSound(soundPlayer.SoundOn);
        }

        private void GoHome()
        {
            pauseView.Hide();
            startView.Show();
        }

        private void UpdateHighScore()
        {
            if (_score.Value <= _highScore)
                return;

            _highScore = _score.Value;
            PlayerPrefs.SetInt(HighScoreKey, _highScore);
            PlayerPrefs.Save();
            scoreView.ShowHighScore(_highScore);
        }

        private void UpdateCoins()
        {
            PlayerPrefs.SetInt(CoinsKey, _bank.Coins);
            PlayerPrefs.Save();
            scoreView.ShowCoins(_bank.Coins);
        }

        private void OnRerollClicked()
        {
            if (!_bank.TrySpend(RerollPrice))
                return;

            UpdateCoins();
            gridView.ClearPreview();
            ClearTray();
            SpawnShapes();

            if (!AnyShapeFits())
                gameOverView.Show(_score.Value);
        }

        private void OnHintClicked()
        {
            ShapeView bestView = null;
            Vector2Int bestOrigin = Vector2Int.zero;
            int bestCleared = -1;

            foreach (ShapeView view in _trayShapes)
            {
                if (_grid.TryFindBestPlacement(view.Shape.Cells, out Vector2Int origin, out int cleared) && cleared > bestCleared)
                {
                    bestView = view;
                    bestOrigin = origin;
                    bestCleared = cleared;
                }
            }

            if (bestView == null || !_bank.TrySpend(HintPrice))
                return;

            UpdateCoins();
            IReadOnlyList<Vector2Int> clearCells = _grid.CellsClearedBy(bestView.Shape.Cells, bestOrigin);
            gridView.ShowPreview(bestView.Shape.Cells, bestOrigin, bestView.BlockSprite, clearCells);
        }
    }
}