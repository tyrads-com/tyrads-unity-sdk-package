#if UNITY_EDITOR
using System;
using TyrAds.Internal;
using TyrAds.Internal.Infrastructure.Network.Data;
using UnityEditor;
using UnityEngine;

namespace TyrAds.Editor.EditorWindows
{
    internal static class EditorHelper
    {
        private const string DocumentationText = "Documentation";

        private static GUIStyle _largeTitleStyle;
        private static GUIStyle _subtitleStyle;
        private static GUIStyle _documentationLinkStyle;

        private static GUIStyle LargeTitleStyle =>
            _largeTitleStyle ??= new GUIStyle
            {
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.LowerLeft,
                fontSize = 16,
            };

        private static GUIStyle SubtitleStyle =>
            _subtitleStyle ??= new GUIStyle
            {
                alignment = TextAnchor.LowerLeft,
                fontSize = 12,
            };

        private static GUIStyle DocumentationLinkStyle =>
            _documentationLinkStyle ??= new GUIStyle(EditorStyles.linkLabel)
            {
                alignment = TextAnchor.LowerLeft,
            };

        public static void DrawHeader(string title)
        {
            ConfigureTextColor();
            Space(3);

            GUILayout.BeginHorizontal();
            GUILayout.Space(10);

            GUILayoutOption rowHeight = GUILayout.Height(Mathf.Ceil(LargeTitleStyle.lineHeight) + 4);
            GUILayout.Label(title, LargeTitleStyle, rowHeight);
            HandleLastRectClick(OpenTyrAdsSite);
            GUILayout.Space(3);
            GUILayout.Label(TyrConstants.Sdk.SdkVersion, SubtitleStyle, rowHeight);

            GUILayout.FlexibleSpace();
            GUILayout.Label(DocumentationText, DocumentationLinkStyle, rowHeight);
            HandleLastRectClick(OpenTyrAdsDocumentation);

            GUILayout.EndHorizontal();

            Divider();
        }

        public static void Space(int spaces)
        {
            for (int i = 0; i < spaces; i++)
            {
                EditorGUILayout.Space();
            }
        }

        public static void BeginBox(bool useBoxMargin = true)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            if (useBoxMargin)
            {
                Space(2);
            }
        }

        public static void EndBox(bool useBoxMargin = true)
        {
            if (useBoxMargin)
            {
                Space(2);
            }

            EditorGUILayout.EndVertical();
        }

        private static void HandleLastRectClick(Action onClick)
        {
            Rect rect = GUILayoutUtility.GetLastRect();
            EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);

            Event e = Event.current;

            if (e.type == EventType.MouseDown && e.button == 0 && rect.Contains(e.mousePosition))
            {
                e.Use();
                onClick?.Invoke();
            }
        }

        private static void OpenTyrAdsSite()
        {
            Application.OpenURL(NetworkConstants.TyrAdsHomepageUrl);
        }

        private static void OpenTyrAdsDocumentation()
        {
            Application.OpenURL(NetworkConstants.DocumentationUrl);
        }

        private static void ConfigureTextColor()
        {
            LargeTitleStyle.normal.textColor = EditorGUIUtility.isProSkin ? Color.white : Color.black;
            SubtitleStyle.normal.textColor = EditorGUIUtility.isProSkin ? Color.white : Color.black;
        }

        private static void Divider(int spacing = 2)
        {
            Space(spacing);
            Rect rect = EditorGUILayout.GetControlRect(false, 1);
            rect.height = 1;
            EditorGUI.DrawRect(rect, new Color(0.5f, 0.5f, 0.5f, 1));
            Space(spacing);
        }
    }
}
#endif
