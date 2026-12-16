using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Internal.UI.CommonComponents
{
    [RequireComponent(typeof(Image))]
    internal class Spinner : MonoBehaviour
    {
        [SerializeField] private bool Rotation = true;
        [Range(-10, 10)] [SerializeField] private float RotationSpeed = 1;
        [SerializeField] private AnimationCurve RotationAnimationCurve = AnimationCurve.Linear(0, 0, 1, 1);
        [SerializeField] private FadeInOut fadeInOut;

        public void Update()
        {
            if (Rotation)
            {
                transform.localEulerAngles = new Vector3(
                    0,
                    0,
                    -360 * RotationAnimationCurve.Evaluate(RotationSpeed * Time.time % 1));
            }
        }

        public void Show()
        {
            fadeInOut.FadeIn();
        }

        public void Hide()
        {
            fadeInOut.FadeOut();
        }

        public void HideImmediately()
        {
            gameObject.SetActive(false);
        }
    }
}
