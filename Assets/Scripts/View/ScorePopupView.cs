using System.Collections;
using TMPro;
using UnityEngine;

namespace BlockPuzzle.View
{
    [RequireComponent(typeof(TMP_Text))]
    public class ScorePopupView : MonoBehaviour
    {
        [SerializeField] private float riseDistance = 150f;
        [SerializeField] private float duration = 0.8f;

        public void Show(int points, Vector3 worldPosition)
        {
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Play(points, worldPosition));
        }

        private IEnumerator Play(int points, Vector3 worldPosition)
        {
            var label = GetComponent<TMP_Text>();
            var rect = (RectTransform)transform;

            label.text = $"+{points}";
            rect.position = worldPosition;
            Vector2 start = rect.anchoredPosition;

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float t = time / duration;
                rect.anchoredPosition = start + Vector2.up * (riseDistance * t);
                label.alpha = 1f - t;
                yield return null;
            }

            gameObject.SetActive(false);
        }
    }
}