using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace FrameSet
{
    [Serializable]
    internal class ResolutionRow
    {
        public bool enabled = true;
        public int width, height;
        public ResolutionRow(int w, int h) { width = w; height = h; }
        public string Ratio
        {
            get
            {
                int a = width, b = height;
                if (a <= 0 || b <= 0) return "—";
                while (b != 0) { int t = b; b = a % b; a = t; }
                return width / a + ":" + height / a;
            }
        }
    }

    internal enum ImageFormat { PNG, JPG }
    [Serializable]
    internal class FrameSetSettings
    {
        public string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots");
        public string prefix = "Screenshot";
        public ImageFormat format;
        public int quality = 95;
        public int key = 2;
        public bool organize = true, timestamp;
        public List<ResolutionRow> rows = new List<ResolutionRow>();
        static string Id => "FrameSet.v2." + Application.dataPath;

        [Serializable]
        class Legacy
        {
            public string folder = "";
            public List<Vector2Int> sizes = null;
        }

        public static FrameSetSettings Load()
        {
            var data = new FrameSetSettings();
            if (EditorPrefs.HasKey(Id))
                JsonUtility.FromJsonOverwrite(EditorPrefs.GetString(Id), data);
            else
            {
                var old = JsonUtility.FromJson<Legacy>(EditorPrefs.GetString("FrameSet.v1." + Application.dataPath, "{}"));
                if (!string.IsNullOrEmpty(old.folder)) data.folder = old.folder;
                if (old.sizes != null)
                    foreach (var s in old.sizes) data.rows.Add(new ResolutionRow(s.x, s.y));
                else data.rows.AddRange(new [] { new ResolutionRow(1920,1080), new ResolutionRow(1080,1920), new ResolutionRow(1080,1080) });
            }
            return data;
        }

        public void Save() => EditorPrefs.SetString(Id, JsonUtility.ToJson(this));

        public List<Vector2Int> Selected()
        {
            var result = new List<Vector2Int>();
            foreach (var row in rows)
            {
                var size = new Vector2Int(row.width, row.height);
                if (row.enabled && !result.Contains(size)) result.Add(size);
            }
            return result;
        }
    }
}
