using TMPro;
using UnityEngine;

namespace BlockPuzzle.View
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text comboLabel;
        [SerializeField] private TMP_Text highScoreLabel;

        public void Show(int score, int combo)
        {
            label.text = score.ToString();
            comboLabel.text = combo >= 2 ? $"Combo x{combo}" : "";
        }

        public void ShowHighScore(int highScore)
        {
            highScoreLabel.text = highScore.ToString();
        }
    }
}