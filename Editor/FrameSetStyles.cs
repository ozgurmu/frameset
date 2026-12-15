using UnityEditor;
using UnityEngine;

namespace FrameSet
{
    internal static class FrameSetStyles
    {
        internal static readonly GUIStyle Title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 19, fixedHeight = 26 };
        internal static readonly GUIStyle Tag = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleRight };
        internal static readonly GUIStyle Ratio = new GUIStyle(EditorStyles.centeredGreyMiniLabel) { fontSize = 11 };
        internal static readonly Color Accent = EditorGUIUtility.isProSkin ? new Color(.39f,.87f,.83f) : new Color(.06f,.41f,.42f);

        internal static void Heading(string text)
        {
            GUILayout.Space(4);
            var rect = EditorGUILayout.GetControlRect(false, 20);
            EditorGUI.DrawRect(new Rect(rect.x, rect.y + 4, 3, 12), Accent);
            rect.xMin += 9;
            EditorGUI.LabelField(rect, text, EditorStyles.miniBoldLabel);
        }
    }
}
