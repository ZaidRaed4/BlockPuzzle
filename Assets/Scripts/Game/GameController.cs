using BlockPuzzle.Core;
using BlockPuzzle.View;
using UnityEngine;
using System.Collections.Generic;
using BlockPuzzle.Ads;
using BlockPuzzle.Analytics;

namespace BlockPuzzle.Game
{
    public class GameController : MonoBehaviour
    {
        private const int ShapesPerTurn = 3;
        private const string HighScoreKey = "HighScore";
        private const string CoinsKey = "Coins";
        private const int StartCoins = 100;
        private const int CoinsPerLine = 100;
        private const int RerollPrice = 1;
        private const int HintPrice = 1;
        private const int UndoPrice = 1;
        private const int AdLinesCleared = 2;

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
        [SerializeField] private PowerUpButton undoButton;
        [SerializeField] private AdPlayer adPlayer;
        [SerializeField] private ScorePopupView scorePopup;
        [SerializeField] private GameAnalytics analytics;

        private readonly List<ShapeView> _trayShapes = new List<ShapeView>();
        private GridBoard _grid;
        private Score _score;
        private int _highScore;
        private Bank _bank;
        private LastMove _lastMove;
        private bool _adUsed;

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

            undoButton.ShowPrice(UndoPrice);
            undoButton.Clicked += OnUndoClicked;

            startView.PlayClicked += StartGame;
            gameOverView.RestartClicked += StartGame;
            pauseView.RestartClicked += StartGame;
            gameOverView.WatchAdClicked += OnWatchAdClicked;

            startView.SettingsClicked += OnSettingsClicked;
            settingsView.SoundClicked += OnSoundClicked;
            settingsView.LanguageChanged += analytics.LogLanguageChange;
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

            _adUsed = false;

            ClearLastMove();
            ClearTray();
            SpawnShapes();

            gameOverView.Hide();
            startView.Hide();
            pauseView.Hide();

            analytics.LogGameStart();
        }

        private void ClearTray()
        {
            foreach (ShapeView view in _trayShapes)
            {
                view.transform.SetParent(null);
                Destroy(view.gameObject);
            }

            _trayShapes.Clear();
        }

        private ShapeData[] PickRandomShapes(int count)
        {
            var picked = new ShapeData[count];
            bool anyfits = false;

            for (int i = 0; i < picked.Length; i++)
            {
                picked[i] = shapes[Random.Range(0, shapes.Length)];

            if (_grid.CanPlaceAnywhere(picked[i].Cells))
                anyfits = true;
            }

            if (!anyfits)
                MakeOneShapeFit(picked);

            return picked;
        }

        private void MakeOneShapeFit(ShapeData[] picked)
        {
            var fitting = new List<ShapeData>();
            
            foreach(ShapeData shape in shapes)
            {
                if (_grid.CanPlaceAnywhere(shape.Cells))
                    fitting.Add(shape);
            }

            if (fitting.Count > 0)
                picked[Random.Range(0, picked.Length)] = fitting[Random.Range(0, fitting.Count)];
        }

        private void SpawnShapes()
        {
            int count = ShapesPerTurn - _trayShapes.Count;

            foreach (ShapeView view in trayView.ShowShapes(PickRandomShapes(count)))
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

            var move = new LastMove
            {
                Grid = _grid.Copy(),
                Score = _score.Copy(),
                Sprites = gridView.GetSprites(),
                Shape = view
            };

            if (_grid.TryPlace(view.Shape.Cells, origin))
            {
                gridView.FillCells(view.Shape.Cells, origin, view.BlockSprite);
                soundPlayer.PlayPlace();
                gridView.ClearCells(_grid.ClearFullLines(out int lines), origin);
                int points = _score.AddPlacement(view.Shape.Cells.Count, lines);
                scoreView.Show(_score.Value, _score.Combo);
                UpdateHighScore();

                if (lines > 0)
                {
                    _bank.Add(lines * CoinsPerLine);
                    UpdateCoins();
                    scorePopup.Show(points, gridView.CellsCenter(view.Shape.Cells, origin));
                    analytics.LogLinesCleared(lines, _score.Combo);
                }

                _trayShapes.Remove(view);
                view.gameObject.SetActive(false);
                ClearLastMove();
                move.NewShapes = _trayShapes.Count == 0;
                _lastMove = move;

                if (move.NewShapes)
                    SpawnShapes();

                if (!AnyShapeFits())
                    ShowGameOver();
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
            analytics.LogPowerUp("reroll", RerollPrice);
            gridView.ClearPreview();
            ClearLastMove();
            if (_trayShapes.Count == ShapesPerTurn)
                ClearTray();
            SpawnShapes();

            if (!AnyShapeFits())
                ShowGameOver();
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
            analytics.LogPowerUp("hint", HintPrice);
            IReadOnlyList<Vector2Int> clearCells = _grid.CellsClearedBy(bestView.Shape.Cells, bestOrigin);
            gridView.ShowPreview(bestView.Shape.Cells, bestOrigin, bestView.BlockSprite, clearCells);
        }

        private void OnUndoClicked()
        {
            if (_lastMove == null || !_bank.TrySpend(UndoPrice))
                return;

            UpdateCoins();
            analytics.LogPowerUp("undo", UndoPrice);
            _grid = _lastMove.Grid;
            _score = _lastMove.Score;
            gridView.SetSprites(_lastMove.Sprites);
            scoreView.Show(_score.Value, _score.Combo);

            if (_lastMove.NewShapes)
                ClearTray();

            _lastMove.Shape.gameObject.SetActive(true);
            _lastMove.Shape.ReturnHome();
            _trayShapes.Add(_lastMove.Shape);
            _lastMove = null;
        }

        private void ShowGameOver()
        {
            gameOverView.Show(_score.Value, !_adUsed && adPlayer.IsReady);
            analytics.LogGameOver(_score.Value, _highScore);
        }

        private void OnWatchAdClicked()
        {
            if (_adUsed)
                return;

            adPlayer.TryShow(ContinueAfterAd);
        }

        private void ContinueAfterAd()
        {
            _adUsed = true;
            analytics.LogAdContinue();
            ClearLastMove();

            var cleared = new List<Vector2Int>(_grid.ClearFullestLines(AdLinesCleared));

            while (!AnyShapeFits())
            {
                IReadOnlyList<Vector2Int> more = _grid.ClearFullestLines(1);

                if (more.Count == 0)
                    break;

                cleared.AddRange(more);
            }

            gridView.ClearCells(cleared, new Vector2Int(_grid.Size / 2, _grid.Size / 2));
            gameOverView.Hide();
        }

        private void ClearLastMove()
        {
            if (_lastMove == null)
                return;

            Destroy(_lastMove.Shape.gameObject);
            _lastMove = null;
        }
    }
}