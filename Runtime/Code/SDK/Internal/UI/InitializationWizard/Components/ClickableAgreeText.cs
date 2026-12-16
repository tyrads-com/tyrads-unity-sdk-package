using System;
using System.Collections.Generic;
using TyrAds.Internal.UI.CommonComponents;
using TyrAds.Internal.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TyrAds.Internal.UI.InitializationWizard.Components
{
    internal class ClickableAgreeText : LocalizedText, IPointerClickHandler
    {
        private const string TosTag = "tos";
        private const string PpTag = "pp";

        public event Action PrivacyClicked;
        public event Action TermsClicked;

        [SerializeField] private Color linkColor = Color.blue;
        [SerializeField] private float tapPadding = 12f;
        [SerializeField] private GlyphVertexText glyphVertexText;

        private string _originLocalizedText;
        private TextLinkRange? _ppLinkRange;
        private TextLinkRange? _tosLinkRange;

        internal Rect[] TermsClickableRects { get; private set; } = Array.Empty<Rect>();
        internal Rect[] PrivacyClickableRects { get; private set; } = Array.Empty<Rect>();
        internal RectTransform TextRectTransform => UIText != null ? UIText.rectTransform : null;

        protected override void Start()
        {
            glyphVertexText.Initialize(UpdateCachedClickableRects);
            base.Start();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (glyphVertexText == null)
            {
                return;
            }

            UpdateText();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (glyphVertexText == null)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                glyphVertexText.rectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPos);

            if (TermsClickableRects.ContainsPoint(localPos))
            {
                TermsClicked.TryToCall();
                return;
            }

            if (PrivacyClickableRects.ContainsPoint(localPos))
            {
                PrivacyClicked.TryToCall();
            }
        }

        public void ApplyMainColor(Color color)
        {
            linkColor = color;
            UpdateText();
        }

        protected override void UpdateText()
        {
            if (glyphVertexText == null)
            {
                return;
            }

            _originLocalizedText = GetLocalizedValue();
            RecalculateLinks(_originLocalizedText);
        }

        private void RecalculateLinks(string rawMessage)
        {
            if (string.IsNullOrEmpty(rawMessage))
            {
                ClearCachedText();
                return;
            }

            string plainVisibleText = rawMessage.GetPlainVisibleText();
            string plainRenderableText = rawMessage.GetPlainRenderableText();

            _tosLinkRange = DefineLinkRange(rawMessage, plainRenderableText, TosTag);
            _ppLinkRange = DefineLinkRange(rawMessage, plainRenderableText, PpTag);

            string htmlStringRGB = ColorUtility.ToHtmlStringRGB(linkColor);

            string formattedText = plainVisibleText
                .ReplaceLinkTextWithColor(htmlStringRGB, _tosLinkRange?.LinkText)
                .ReplaceLinkTextWithColor(htmlStringRGB, _ppLinkRange?.LinkText);

            glyphVertexText.supportRichText = true;
            glyphVertexText.text = formattedText;

            UpdateCachedClickableRects();
        }

        private void ClearCachedText()
        {
            _tosLinkRange = null;
            _ppLinkRange = null;

            TermsClickableRects = Array.Empty<Rect>();
            PrivacyClickableRects = Array.Empty<Rect>();

            if (glyphVertexText != null)
            {
                glyphVertexText.text = string.Empty;
            }
        }

        private void UpdateCachedClickableRects()
        {
            string plainText = _originLocalizedText.GetPlainRenderableText();
            TermsClickableRects = BuildClickableRects(plainText, _tosLinkRange);
            PrivacyClickableRects = BuildClickableRects(plainText, _ppLinkRange);
        }

        private Rect[] BuildClickableRects(string visibleText, TextLinkRange? linkRange)
        {
            if (string.IsNullOrEmpty(visibleText) || linkRange is not { Length: > 0, })
            {
                return Array.Empty<Rect>();
            }

            TextLinkRange range = linkRange.Value;
            IReadOnlyList<Rect> glyphRects = glyphVertexText.RenderedGlyphRects;

            if (glyphRects == null || glyphRects.Count == 0 || visibleText.Length != glyphRects.Count)
            {
                return Array.Empty<Rect>();
            }

            List<Rect> clickableRects = new();
            Rect? currentRect = null;

            for (int charIndex = 0; charIndex < range.Length; charIndex++)
            {
                int glyphRectIndex = charIndex + range.RenderableStart;
                Rect glyphRect = glyphRects[glyphRectIndex];

                if (currentRect.HasValue && ShouldMerge(currentRect.Value, glyphRect))
                {
                    Rect merged = currentRect.Value;
                    merged.xMin = Mathf.Min(merged.xMin, glyphRect.xMin);
                    merged.xMax = Mathf.Max(merged.xMax, glyphRect.xMax);
                    merged.yMin = Mathf.Min(merged.yMin, glyphRect.yMin);
                    merged.yMax = Mathf.Max(merged.yMax, glyphRect.yMax);
                    currentRect = merged;

                    continue;
                }

                if (currentRect.HasValue)
                {
                    clickableRects.Add(currentRect.Value.Expand(tapPadding, tapPadding));
                }

                currentRect = glyphRect;
            }

            if (currentRect.HasValue)
            {
                clickableRects.Add(currentRect.Value.Expand(tapPadding, tapPadding));
            }

            return clickableRects.ToArray();
        }

        private static TextLinkRange? DefineLinkRange(string message, string plainRenderableText, string tagName)
        {
            string open = $"<{tagName}>";
            string close = $"</{tagName}>";

            int openTagIndex = message.IndexOf(open, StringComparison.Ordinal);
            int contentStart = openTagIndex + open.Length;
            int closeTagIndex = message.IndexOf(close, contentStart, StringComparison.Ordinal);

            if (openTagIndex < 0 || closeTagIndex < 0)
            {
                return null;
            }

            string tagInnerText = message.Substring(contentStart, closeTagIndex - contentStart).GetPlainVisibleText();
            string tagRenderableText = tagInnerText.GetPlainRenderableText();
            int linkStartIndex = plainRenderableText.IndexOf(tagRenderableText, StringComparison.Ordinal);

            if (linkStartIndex < 0)
            {
                return null;
            }

            return new TextLinkRange(tagInnerText, tagRenderableText, linkStartIndex, tagRenderableText.Length);
        }

        private static bool ShouldMerge(Rect currentRect, Rect nextRect)
        {
            const float tolerance = 13f;

            return currentRect.yMin < nextRect.yMax &&
                nextRect.xMin <= currentRect.xMax + tolerance;
        }
    }
}
