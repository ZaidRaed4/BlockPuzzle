using TMPro;
using UnityEngine;

namespace BlockPuzzle.View
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text comboLabel;

        public void Show(int score, int combo)
        {
            label.text = score.ToString();
            comboLabel.text = combo >= 2 ? $"Combo x{combo}" : "";
        }
    }
}