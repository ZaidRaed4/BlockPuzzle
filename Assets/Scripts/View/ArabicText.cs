using RTLTMPro;
using TMPro;
using UnityEngine;

namespace BlockPuzzle.View
{
    [RequireComponent(typeof(TMP_Text))]
    public class ArabicText : MonoBehaviour
    {
        private readonly FastStringBuilder _fixedText = new FastStringBuilder(RTLSupport.DefaultBufferSize);

        public void SetText(string value)
        {
            var label = GetComponent<TMP_Text>();

            if (!TextUtils.IsRTLInput(value))
            {
                label.isRightToLeftText = false;
                label.text = value;
                return;
            }

            _fixedText.Clear();
            RTLSupport.FixRTL(value, _fixedText, farsi: false, fixTextTags: true, preserveNumbers: true);
            _fixedText.Reverse();

            label.isRightToLeftText = true;
            label.text = _fixedText.ToString();
        }
    }
}