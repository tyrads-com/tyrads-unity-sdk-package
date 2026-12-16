using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Internal.UI.CommonComponents
{
    [RequireComponent(typeof(Text))]
    internal class AutoTextTruncator : MonoBehaviour
    {
        private const string Ellipsis = "…";

        [SerializeField] private Text uiText;
        [SerializeField] private bool singleLine = true;

        private string _currentMessage;
        private Coroutine _truncateRoutine;

        private void OnEnable()
        {
            ConfigureTextWrapping();
            StartTruncateRoutine(uiText.text);
        }

        public void Refresh()
        {
            Truncate(_currentMessage);
        }

        public void Truncate(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            _currentMessage = message;
            ConfigureTextWrapping();
            uiText.text = message;
            StartTruncateRoutine(message);
        }

        private void ConfigureTextWrapping()
        {
            uiText.horizontalOverflow = singleLine
                ? HorizontalWrapMode.Overflow
                : HorizontalWrapMode.Wrap;

            uiText.verticalOverflow = VerticalWrapMode.Truncate;
        }

        private void StartTruncateRoutine(string message)
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            if (_truncateRoutine != null)
            {
                StopCoroutine(_truncateRoutine);
            }

            _truncateRoutine = StartCoroutine(TruncateRoutine(message));
        }

        private IEnumerator TruncateRoutine(string message)
        {
            // Wait for the parent layout to rebuild, so the Text component's RectTransform size is updated
            yield return new WaitForSeconds(0.1f);

            Rect rect = uiText.rectTransform.rect;
            float maxWidth = Mathf.Abs(rect.width);
            float maxHeight = Mathf.Abs(rect.height);

            TextGenerationSettings settings = uiText.GetGenerationSettings(rect.size);

            float prefWidth = uiText.cachedTextGeneratorForLayout.GetPreferredWidth(message, settings) /
                uiText.pixelsPerUnit;

            float prefHeight = uiText.cachedTextGeneratorForLayout.GetPreferredHeight(message, settings) /
                uiText.pixelsPerUnit;

            bool isWrap = uiText.horizontalOverflow == HorizontalWrapMode.Wrap;

            if (IsTextFitted(prefWidth, maxWidth, prefHeight, maxHeight, isWrap))
            {
                yield break;
            }

            Truncate(message, settings, maxWidth, maxHeight, isWrap);
        }

        private void Truncate(
            string message,
            TextGenerationSettings settings,
            float maxWidth,
            float maxHeight,
            bool isWrap)
        {
            StringBuilder stringBuilder = new(message);

            while (stringBuilder.Length > 0)
            {
                stringBuilder.Length--;
                string candidate = stringBuilder + Ellipsis;

                float width = uiText.cachedTextGeneratorForLayout.GetPreferredWidth(candidate, settings) /
                    uiText.pixelsPerUnit;

                float height = uiText.cachedTextGeneratorForLayout.GetPreferredHeight(candidate, settings) /
                    uiText.pixelsPerUnit;

                bool fits = (isWrap || width <= maxWidth) && height <= maxHeight;

                if (!fits)
                {
                    continue;
                }

                uiText.text = candidate;

                return;
            }

            uiText.text = Ellipsis;
        }

        private static bool IsTextFitted(
            float prefWidth,
            float maxWidth,
            float prefHeight,
            float maxHeight,
            bool isWrap)
        {
            return (isWrap || prefWidth <= maxWidth) && prefHeight <= maxHeight;
        }
    }
}
