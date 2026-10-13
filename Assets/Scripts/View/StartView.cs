using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlockPuzzle.View
{
    public class StartView : MonoBehaviour
    {
        [SerializeField] private Button playButton;

        public event Action PlayClicked;

        private void Awake()
        {
            playButton.onClick.AddListener(OnPlayButton);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void OnPlayButton()
        {
            PlayClicked?.Invoke();
        }
    }
}