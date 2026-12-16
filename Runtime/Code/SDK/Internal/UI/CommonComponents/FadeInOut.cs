using System.Collections;
using UnityEngine;

namespace TyrAds.Internal.UI.CommonComponents
{
    [RequireComponent(typeof(CanvasGroup))]
    internal class FadeInOut : MonoBehaviour
    {
        [SerializeField] private float fadeDurationSeconds = .5f;
        [SerializeField] private CanvasGroup canvasGroup;

        private Coroutine _animationRoutine;
        private float _targetAlpha;

        private void OnEnable()
        {
            RunAnimation(_targetAlpha);
        }

        private void OnDisable()
        {
            StopAnimation();
            canvasGroup.alpha = 0;
        }

        [ContextMenu(nameof(FadeIn))]
        public void FadeIn()
        {
            gameObject.SetActive(true);

            _targetAlpha = 1f;

            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            RunAnimation(_targetAlpha);
        }

        [ContextMenu(nameof(FadeOut))]
        public void FadeOut()
        {
            _targetAlpha = 0f;

            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            RunAnimation(_targetAlpha);
        }

        private void RunAnimation(float targetAlpha)
        {
            _animationRoutine = StartCoroutine(Animate(targetAlpha));
        }

        private IEnumerator Animate(float targetAlpha)
        {
            StopAnimation();

            float startAlpha = canvasGroup.alpha;
            float time = 0f;

            while (time < fadeDurationSeconds)
            {
                time += Time.deltaTime;
                float t = time / fadeDurationSeconds;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);

                yield return null;
            }

            canvasGroup.alpha = targetAlpha;

            if (targetAlpha == 0)
            {
                gameObject.SetActive(false);
            }
        }

        private void StopAnimation()
        {
            if (_animationRoutine == null)
            {
                return;
            }

            StopCoroutine(_animationRoutine);
            _animationRoutine = null;
        }
    }
}
