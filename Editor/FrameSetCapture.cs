using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FrameSet
{
    internal static class FrameSetCapture
    {
        internal static string Validate(FrameSetSettings data, List<Vector2Int> sizes)
        {
            if (sizes.Count == 0) return "Enable at least one resolution.";
            if (string.IsNullOrWhiteSpace(data.prefix) || data.prefix.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return "Enter a valid file prefix.";
            int limit = Mathf.Min(8192, SystemInfo.maxTextureSize);
            foreach (var s in sizes)
                if (s.x < 1 || s.y < 1 || s.x > limit || s.y > limit || (long)s.x*s.y > 33554432)
                    return "Use 1–" + limit + " px per side, up to 33,554,432 pixels.";
            return null;
        }

        internal static string[] Paths(FrameSetSettings data, List<Vector2Int> sizes)
        {
            string stamp = data.timestamp ? DateTime.Now.ToString("_yyyyMMdd_HHmmss") : "";
            string extension = data.format == ImageFormat.PNG ? ".png" : ".jpg";
            var stems = new List<string>();
            foreach (var s in sizes)
            {
                string size = s.x + "x" + s.y;
                string dir = data.organize ? Path.Combine(data.folder, size) : data.folder;
                Directory.CreateDirectory(dir);
                stems.Add(Path.Combine(dir, data.prefix.Trim() + "_" + size + stamp + "_"));
            }
            int index = 1;
            while (true)
            {
                var paths = stems.ConvertAll(stem => stem + index.ToString("D3") + extension);
                if (!paths.Exists(File.Exists)) return paths.ToArray();
                index++;
            }
        }

        public static void Save(Camera cam, Vector2Int size, FrameSetSettings data, string path)
        {
            byte[] bytes = Render(cam, size, data);
            if (bytes == null || bytes.Length == 0) throw new IOException("Image encoding failed.");
            using (var file = new FileStream(path, FileMode.CreateNew))
                file.Write(bytes, 0, bytes.Length);
        }

        private static byte[] Render(Camera cam, Vector2Int size, FrameSetSettings data)
        {
            var previous = RenderTexture.active;
            var target = cam.targetTexture;
            float aspect = cam.aspect;
            bool automatic = Mathf.Approximately(aspect, cam.pixelWidth / (float)Mathf.Max(1, cam.pixelHeight));
            var rt = RenderTexture.GetTemporary(size.x, size.y, 24, RenderTextureFormat.ARGB32);
            Texture2D cpu = null;
            try
            {
                cam.targetTexture = rt;
                cam.aspect = (float)size.x / size.y;
                RenderTexture.active = rt;
                GL.Clear(true, true, Color.black);
                cam.Render();
                RenderTexture.active = rt;
                cpu = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
                cpu.ReadPixels(new Rect(0,0,size.x,size.y), 0, 0, false);
                return data.format == ImageFormat.PNG ? cpu.EncodeToPNG() : cpu.EncodeToJPG(data.quality);
            }
            finally
            {
                cam.targetTexture = target;
                if (automatic) cam.ResetAspect();
                else cam.aspect = aspect;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
                if (cpu) UnityEngine.Object.DestroyImmediate(cpu);
            }
        }
    }
}
