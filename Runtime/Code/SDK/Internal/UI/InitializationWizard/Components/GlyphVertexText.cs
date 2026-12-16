using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Internal.UI.InitializationWizard.Components
{
    internal class GlyphVertexText : Text
    {
        private readonly List<UIVertex> _renderedVertices = new();

        private Action _renderUpdatedCallback;

        public List<Rect> RenderedGlyphRects { get; private set; } = new();

        public void Initialize(Action renderUpdatedCallback)
        {
            _renderUpdatedCallback = renderUpdatedCallback;

            if (_renderedVertices.Count > 0)
            {
                _renderUpdatedCallback?.Invoke();
            }
        }

        private static List<Rect> BuildGlyphRects(List<UIVertex> verts)
        {
            const float tolerance = 0.01f;
            List<Rect> rects = new();

            for (int i = 0; i + 5 < verts.Count; i += 6)
            {
                float xMin = Mathf.Min(
                    verts[i + 0].position.x,
                    verts[i + 1].position.x,
                    verts[i + 2].position.x,
                    verts[i + 3].position.x,
                    verts[i + 4].position.x,
                    verts[i + 5].position.x);

                float xMax = Mathf.Max(
                    verts[i + 0].position.x,
                    verts[i + 1].position.x,
                    verts[i + 2].position.x,
                    verts[i + 3].position.x,
                    verts[i + 4].position.x,
                    verts[i + 5].position.x);

                float yMin = Mathf.Min(
                    verts[i + 0].position.y,
                    verts[i + 1].position.y,
                    verts[i + 2].position.y,
                    verts[i + 3].position.y,
                    verts[i + 4].position.y,
                    verts[i + 5].position.y);

                float yMax = Mathf.Max(
                    verts[i + 0].position.y,
                    verts[i + 1].position.y,
                    verts[i + 2].position.y,
                    verts[i + 3].position.y,
                    verts[i + 4].position.y,
                    verts[i + 5].position.y);

                if (xMax - xMin <= tolerance || yMax - yMin <= tolerance)
                {
                    continue;
                }

                rects.Add(Rect.MinMaxRect(xMin, yMin, xMax, yMax));
            }

            return rects;
        }

        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            base.OnPopulateMesh(toFill);
            _renderedVertices.Clear();
            toFill.GetUIVertexStream(_renderedVertices);
            RenderedGlyphRects = BuildGlyphRects(_renderedVertices);
            _renderUpdatedCallback?.Invoke();
        }
    }
}
