/*
 * EasingCore (https://github.com/setchi/EasingCore)
 * Copyright (c) 2019 setchi
 * Licensed under MIT (https://github.com/setchi/EasingCore/blob/master/LICENSE)
 */

using UnityEngine;

// ReSharper disable ArrangeRedundantParentheses

namespace TyrAds.Internal.Utility
{
    internal enum Ease
    {
        Linear,
        InBack,
        InBounce,
        InCirc,
        InCubic,
        InElastic,
        InExpo,
        InQuad,
        InQuart,
        InQuint,
        InSine,
        OutBack,
        OutBounce,
        OutCirc,
        OutCubic,
        OutElastic,
        OutExpo,
        OutQuad,
        OutQuart,
        OutQuint,
        OutSine,
        InOutBack,
        InOutBounce,
        InOutCirc,
        InOutCubic,
        InOutElastic,
        InOutExpo,
        InOutQuad,
        InOutQuart,
        InOutQuint,
        InOutSine,
    }

    public delegate float EasingFunction(float t);

    internal static class Easing
    {
        /// <summary>
        /// Gets the easing function
        /// </summary>
        /// <param name="type">Ease type</param>
        /// <returns>Easing function</returns>
        public static EasingFunction Get(Ease type)
        {
            return type switch
            {
                Ease.Linear => Linear,
                Ease.InBack => InBack,
                Ease.InBounce => InBounce,
                Ease.InCirc => InCirc,
                Ease.InCubic => InCubic,
                Ease.InElastic => InElastic,
                Ease.InExpo => InExpo,
                Ease.InQuad => InQuad,
                Ease.InQuart => InQuart,
                Ease.InQuint => InQuint,
                Ease.InSine => InSine,
                Ease.OutBack => OutBack,
                Ease.OutBounce => OutBounce,
                Ease.OutCirc => OutCirc,
                Ease.OutCubic => OutCubic,
                Ease.OutElastic => OutElastic,
                Ease.OutExpo => OutExpo,
                Ease.OutQuad => OutQuad,
                Ease.OutQuart => OutQuart,
                Ease.OutQuint => OutQuint,
                Ease.OutSine => OutSine,
                Ease.InOutBack => InOutBack,
                Ease.InOutBounce => InOutBounce,
                Ease.InOutCirc => InOutCirc,
                Ease.InOutCubic => InOutCubic,
                Ease.InOutElastic => InOutElastic,
                Ease.InOutExpo => InOutExpo,
                Ease.InOutQuad => InOutQuad,
                Ease.InOutQuart => InOutQuart,
                Ease.InOutQuint => InOutQuint,
                Ease.InOutSine => InOutSine,
                _ => Linear,
            };

            float Linear(float t)
            {
                return t;
            }

            float InBack(float t)
            {
                return t * t * t - t * Mathf.Sin(t * Mathf.PI);
            }

            float OutBack(float t)
            {
                return 1f - InBack(1f - t);
            }

            float InOutBack(float t)
            {
                return t < 0.5f
                    ? 0.5f * InBack(2f * t)
                    : 0.5f * OutBack(2f * t - 1f) + 0.5f;
            }

            float InBounce(float t)
            {
                return 1f - OutBounce(1f - t);
            }

            float OutBounce(float t)
            {
                return t < 4f / 11.0f ? (121f * t * t) / 16.0f :
                    t < 8f / 11.0f ? (363f / 40.0f * t * t) - (99f / 10.0f * t) + 17f / 5.0f :
                    t < 9f / 10.0f ? (4356f / 361.0f * t * t) - (35442f / 1805.0f * t) + 16061f / 1805.0f :
                    (54f / 5.0f * t * t) - (513f / 25.0f * t) + 268f / 25.0f;
            }

            float InOutBounce(float t)
            {
                return t < 0.5f
                    ? 0.5f * InBounce(2f * t)
                    : 0.5f * OutBounce(2f * t - 1f) + 0.5f;
            }

            float InCirc(float t)
            {
                return 1f - Mathf.Sqrt(1f - (t * t));
            }

            float OutCirc(float t)
            {
                return Mathf.Sqrt((2f - t) * t);
            }

            float InOutCirc(float t)
            {
                return t < 0.5f
                    ? 0.5f * (1 - Mathf.Sqrt(1f - 4f * (t * t)))
                    : 0.5f * (Mathf.Sqrt(-((2f * t) - 3f) * ((2f * t) - 1f)) + 1f);
            }

            float InCubic(float t)
            {
                return t * t * t;
            }

            float OutCubic(float t)
            {
                return InCubic(t - 1f) + 1f;
            }

            float InOutCubic(float t)
            {
                return t < 0.5f
                    ? 4f * t * t * t
                    : 0.5f * InCubic(2f * t - 2f) + 1f;
            }

            float InElastic(float t)
            {
                return Mathf.Sin(13f * (Mathf.PI * 0.5f) * t) * Mathf.Pow(2f, 10f * (t - 1f));
            }

            float OutElastic(float t)
            {
                return Mathf.Sin(-13f * (Mathf.PI * 0.5f) * (t + 1)) * Mathf.Pow(2f, -10f * t) + 1f;
            }

            float InOutElastic(float t)
            {
                return t < 0.5f
                    ? 0.5f * Mathf.Sin(13f * (Mathf.PI * 0.5f) * (2f * t)) * Mathf.Pow(2f, 10f * ((2f * t) - 1f))
                    : 0.5f *
                    (Mathf.Sin(-13f * (Mathf.PI * 0.5f) * ((2f * t - 1f) + 1f)) * Mathf.Pow(2f, -10f * (2f * t - 1f)) +
                        2f);
            }

            float InExpo(float t)
            {
                return Mathf.Approximately(0.0f, t) ? t : Mathf.Pow(2f, 10f * (t - 1f));
            }

            float OutExpo(float t)
            {
                return Mathf.Approximately(1.0f, t) ? t : 1f - Mathf.Pow(2f, -10f * t);
            }

            float InOutExpo(float v)
            {
                return Mathf.Approximately(0.0f, v) || Mathf.Approximately(1.0f, v)
                    ? v
                    : v < 0.5f
                        ? 0.5f * Mathf.Pow(2f, (20f * v) - 10f)
                        : -0.5f * Mathf.Pow(2f, (-20f * v) + 10f) + 1f;
            }

            float InQuad(float t)
            {
                return t * t;
            }

            float OutQuad(float t)
            {
                return -t * (t - 2f);
            }

            float InOutQuad(float t)
            {
                return t < 0.5f
                    ? 2f * t * t
                    : -2f * t * t + 4f * t - 1f;
            }

            float InQuart(float t)
            {
                return t * t * t * t;
            }

            float OutQuart(float t)
            {
                float u = t - 1f;

                return u * u * u * (1f - t) + 1f;
            }

            float InOutQuart(float t)
            {
                return t < 0.5f
                    ? 8f * InQuart(t)
                    : -8f * InQuart(t - 1f) + 1f;
            }

            float InQuint(float t)
            {
                return t * t * t * t * t;
            }

            float OutQuint(float t)
            {
                return InQuint(t - 1f) + 1f;
            }

            float InOutQuint(float t)
            {
                return t < 0.5f
                    ? 16f * InQuint(t)
                    : 0.5f * InQuint(2f * t - 2f) + 1f;
            }

            float InSine(float t)
            {
                return Mathf.Sin((t - 1f) * (Mathf.PI * 0.5f)) + 1f;
            }

            float OutSine(float t)
            {
                return Mathf.Sin(t * (Mathf.PI * 0.5f));
            }

            float InOutSine(float t)
            {
                return 0.5f * (1f - Mathf.Cos(t * Mathf.PI));
            }
        }
    }
}
