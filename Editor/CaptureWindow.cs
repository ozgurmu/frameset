using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static FrameSet.FrameSetStyles;
using static FrameSet.FrameSetPresets;

namespace FrameSet
{
    public sealed class CaptureWindow : EditorWindow
    {
        FrameSetSettings data;
        [SerializeField] Camera source;
        Vector2 scroll;
        bool held;
        string status;
        MessageType severity;

        [MenuItem("Tools/FrameSet")]
        public static void Open() => GetWindow<CaptureWindow>("FrameSet");

        void OnEnable()
        {
            minSize = new Vector2(350, 390);
            data = FrameSetSettings.Load();
            EditorApplication.update += Poll;
        }

        void OnDisable() => EditorApplication.update -= Poll;

        void Poll()
        {
            if (!EditorApplication.isPlaying || EditorApplication.isPaused ||
                !focusedWindow || focusedWindow.GetType().Name != "GameView")
            {
                held = false;
                return;
            }
            string label = Keys[data.key];
#if ENABLE_INPUT_SYSTEM
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            bool pressed = keyboard != null && keyboard[(UnityEngine.InputSystem.Key)Enum.Parse(typeof(UnityEngine.InputSystem.Key), label)].isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER
            bool pressed = Input.GetKey((KeyCode)Enum.Parse(typeof(KeyCode), label));
#else
            bool pressed = false;
#endif
            bool trigger = pressed && !held;
            held = pressed;
            if (trigger) Capture();
        }

        void OnGUI()
        {
            float oldWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 92;
            using (new EditorGUILayout.VerticalScope(GUILayout.ExpandHeight(true)))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label("FrameSet", Title);
                    GUILayout.FlexibleSpace();
                    GUILayout.Label("v0.2.0", Tag, GUILayout.Height(26));
                }
                GUILayout.Label("Multi-resolution capture", EditorStyles.miniLabel);
                EditorGUI.BeginChangeCheck();
                scroll = EditorGUILayout.BeginScrollView(scroll);
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    Heading("CAPTURE SETTINGS");
                    EditorGUI.BeginChangeCheck();
                    source = (Camera)EditorGUILayout.ObjectField(new GUIContent("Camera", "Leave empty to use Camera.main"), source, typeof(Camera), true);
                    if (EditorGUI.EndChangeCheck()) status = null;
                    if (!source) EditorGUILayout.LabelField(" ", "Using Main Camera", EditorStyles.miniLabel);
                    data.key = EditorGUILayout.Popup("Hotkey", data.key, Keys);
                    data.format = (ImageFormat)EditorGUILayout.EnumPopup("Format", data.format);
                    if (data.format == ImageFormat.JPG) data.quality = EditorGUILayout.IntSlider("Quality", data.quality, 1, 100);
                    data.prefix = EditorGUILayout.TextField("File prefix", data.prefix);
                }
                DrawSizes();
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    Heading("OUTPUT");
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.Label(new GUIContent(Path.GetFileName(data.folder), data.folder), EditorStyles.textField, GUILayout.ExpandWidth(true), GUILayout.MinWidth(30));
                        if (GUILayout.Button("Browse…", GUILayout.Width(76)))
                        {
                            string path = EditorUtility.OpenFolderPanel("Choose output folder", data.folder, "");
                            if (path.Length > 0) { data.folder = path; GUI.changed = true; }
                        }
                    }
                    data.organize = EditorGUILayout.ToggleLeft("Organize by resolution", data.organize);
                    data.timestamp = EditorGUILayout.ToggleLeft("Include timestamp", data.timestamp);
                }
                EditorGUILayout.EndScrollView();
                if (EditorGUI.EndChangeCheck()) { data.Save(); status = null; }
                var sizes = data.Selected();
                string error = FrameSetCapture.Validate(data, sizes);
                using (new EditorGUILayout.HorizontalScope())
                {
                    Color prev = GUI.backgroundColor;
                    GUI.backgroundColor = new Color(.42f,.88f,.84f);
                    using (new EditorGUI.DisabledScope(error != null))
                        if (GUILayout.Button("Capture All  (" + sizes.Count + ")", GUILayout.Height(32))) Capture();
                    GUI.backgroundColor = prev;
                    using (new EditorGUI.DisabledScope(!Directory.Exists(data.folder)))
                        if (GUILayout.Button("Open Folder", GUILayout.Width(100), GUILayout.Height(32)))
                            EditorUtility.RevealInFinder(data.folder + Path.DirectorySeparatorChar);
                }
                EditorGUILayout.HelpBox(error ?? status ?? ("Ready  •  Press " + Keys[data.key] + " in Game view during Play Mode."),
                    error != null ? MessageType.Warning : status == null ? MessageType.None : severity);
            }
            EditorGUIUtility.labelWidth = oldWidth;
        }

        void DrawSizes()
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                Heading("RESOLUTIONS");
                for (int group = 0; group < Sizes.Length; group += 3)
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int j = group; j < group + 3; j++)
                    {
                        var p = Sizes[j];
                        if (!GUILayout.Button(new GUIContent(p.label, p.width + " × " + p.height))) continue;
                        var match = data.rows.Find(r => r.width == p.width && r.height == p.height);
                        if (match == null) data.rows.Add(new ResolutionRow(p.width, p.height));
                        else match.enabled = true;
                        GUI.changed = true;
                    }
                }
                GUILayout.Space(4);
                for (int i = 0; i < data.rows.Count; i++)
                {
                    var row = data.rows[i];
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        row.enabled = EditorGUILayout.Toggle(row.enabled, GUILayout.Width(18));
                        row.width = EditorGUILayout.IntField(row.width, GUILayout.MinWidth(38));
                        GUILayout.Label("×", GUILayout.Width(12));
                        row.height = EditorGUILayout.IntField(row.height, GUILayout.MinWidth(38));
                        GUILayout.Label(row.Ratio, Ratio, GUILayout.Width(56));
                        if (GUILayout.Button("Swap", GUILayout.Width(44)))
                        {
                            (row.width,row.height) = (row.height,row.width);
                            GUI.changed = true;
                        }
                        if (GUILayout.Button(new GUIContent("×", "Remove"), GUILayout.Width(22)))
                        {
                            data.rows.RemoveAt(i);
                            GUI.changed = true;
                            break;
                        }
                    }
                }
                if (GUILayout.Button("+ Add Resolution"))
                {
                    data.rows.Add(new ResolutionRow(1920,1080));
                    GUI.changed = true;
                }
            }
        }

        void Capture()
        {
            int saved = 0;
            try
            {
                Camera cam = source ? source : Camera.main;
                if (!cam) throw new InvalidOperationException("Select a camera or assign the MainCamera tag.");
                var sizes = data.Selected();
                string error = FrameSetCapture.Validate(data, sizes);
                if (error != null) throw new InvalidOperationException(error);
                var paths = FrameSetCapture.Paths(data, sizes);
                for (; saved < sizes.Count; saved++)
                    FrameSetCapture.Save(cam, sizes[saved], data, paths[saved]);
                status = "Saved " + saved + " " + data.format + " file(s) to " + data.folder;
                severity = MessageType.Info;
                Debug.Log("[FrameSet] " + status);
            }
            catch (Exception ex)
            {
                status = "Saved " + saved + ". " + ex.Message;
                severity = MessageType.Error;
                Debug.LogError("[FrameSet] " + status);
            }
            Repaint();
        }
    }
}
