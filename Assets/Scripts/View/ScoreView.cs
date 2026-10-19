using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace BlockPuzzle.View
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private LocalizeStringEvent comboText;
        [SerializeField] private TMP_Text highScoreLabel;
        [SerializeField] private TMP_Text coinsLabel;

        public void Show(int score, int combo)
        {
            label.text = score.ToString();
            comboText.StringReference.Arguments = new object[] { combo };
            comboText.RefreshString();
            comboText.gameObject.SetActive(combo >= 2);
        }

        public void ShowHighScore(int highScore)
        {
            highScoreLabel.text = highScore.ToString();
        }

        public void ShowCoins(int coins)
        {
            coinsLabel.text = coins.ToString();
        }
    }
}