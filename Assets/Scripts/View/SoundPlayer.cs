using UnityEngine;

namespace BlockPuzzle.View
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundPlayer : MonoBehaviour
    {
        private const string SoundOnKey = "SoundOn";

        [SerializeField] private AudioClip placeClip;

        private AudioSource _source;

        public bool SoundOn
        {
            get => !_source.mute;
            set
            {
                _source.mute = !value;
                PlayerPrefs.SetInt(SoundOnKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.mute = PlayerPrefs.GetInt(SoundOnKey, 1) == 0;
        }

        public void PlayPlace()
        {
            _source.pitch = Random.Range(0.95f, 1.05f);
            _source.PlayOneShot(placeClip);
        }
    }
}