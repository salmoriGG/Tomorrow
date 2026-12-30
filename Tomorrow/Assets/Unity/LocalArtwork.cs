using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Tomorrow
{
    public static class LocalArtwork
    {
        const int MaxBytes = 24 * 1024 * 1024;
        const int MaxSide = 8192;
        const int MaxPixels = 16777216;
        const int OutputSide = 2048;

        public static string Pick(string saveDirectory, out string error)
        {
            error = "artworkPickerError";
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            Texture2D original = null, resized = null;
            try
            {
                string file = SelectFile(out bool cancelled);
                if (file == null)
                {
                    if (cancelled) error = null;
                    return null;
                }
                error = "artworkFormatError";
                string extension = Path.GetExtension(file).ToLowerInvariant();
                bool png = extension == ".png";
                if (!png && extension != ".jpg" && extension != ".jpeg") return null;
                error = "artworkReadError";
                byte[] data = Read(file);
                if (data == null) { error = "artworkSizeError"; return null; }
                error = "artworkFormatError";
                data = ArtworkImage.Filter(data, png, out int width, out int height);
                if (data == null) return null;
                if (width > MaxSide || height > MaxSide || (long)width * height > MaxPixels)
                {
                    error = "artworkSizeError";
                    return null;
                }
                original = Decode(data, width, height, false);
                if (!original) return null;
                error = "artworkWriteError";
                if (Math.Max(width, height) > OutputSide) resized = Resize(original);
                byte[] encoded = ImageConversion.EncodeToPNG(resized ? resized : original);
                if (encoded == null || encoded.Length == 0 || encoded.Length > MaxBytes) return null;
                string folder = Folder(saveDirectory, true);
                string id = Guid.NewGuid().ToString("N");
                string target = Path.Combine(folder, id + ".png");
                string temp = target + ".tmp";
                bool created = false;
                try
                {
                    using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        created = true;
                        stream.Write(encoded, 0, encoded.Length);
                        stream.Flush(true);
                    }
                    File.Move(temp, target);
                    created = false;
                }
                finally { if (created) File.Delete(temp); }
                error = null;
                return id;
            }
            catch (Exception) { return null; }
            finally
            {
                if (resized) UnityEngine.Object.Destroy(resized);
                if (original) UnityEngine.Object.Destroy(original);
            }
#else
            return null;
#endif
        }

        public static Texture2D Load(string saveDirectory, string id)
        {
            if (id == null || id.Length != 32) return null;
            foreach (char c in id)
                if (!(c >= '0' && c <= '9' || c >= 'a' && c <= 'f')) return null;
            try
            {
                byte[] data = Read(Path.Combine(Folder(saveDirectory, false), id + ".png"));
                if (data == null) return null;
                data = ArtworkImage.Filter(data, true, out int width, out int height);
                if (data == null || width > OutputSide || height > OutputSide) return null;
                return Decode(data, width, height, true);
            }
            catch (Exception) { return null; }
        }

        static string Folder(string root, bool create)
        {
            if (string.IsNullOrWhiteSpace(root)) throw new IOException();
            string folder = Path.Combine(Path.GetFullPath(root), "Artwork");
            if (create) Directory.CreateDirectory(folder);
            if ((File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0) throw new IOException();
            return folder;
        }

        static byte[] Read(string path)
        {
            if (path.Length < 3 || path[1] != ':' || path[2] != '\\' || path.IndexOf(':', 2) >= 0)
                throw new IOException();
            var type = new DriveInfo(Path.GetPathRoot(path)).DriveType;
            if (type != DriveType.Fixed && type != DriveType.Removable && type != DriveType.CDRom && type != DriveType.Ram)
                throw new IOException();
            if ((File.GetAttributes(path) & (FileAttributes.ReparsePoint | FileAttributes.Offline | FileAttributes.Directory)) != 0)
                throw new IOException();
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            long size = stream.Length;
            if (size <= 0 || size > MaxBytes) return null;
            byte[] data = new byte[(int)size];
            for (int offset = 0; offset < data.Length;)
            {
                int count = stream.Read(data, offset, data.Length - offset);
                if (count == 0) throw new EndOfStreamException();
                offset += count;
            }
            return data;
        }

        static Texture2D Decode(byte[] data, int width, int height, bool discardPixels)
        {
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            bool valid = false;
            try
            {
                if (!ImageConversion.LoadImage(image, data, discardPixels) || image.width != width || image.height != height)
                    return null;
                image.wrapMode = TextureWrapMode.Clamp;
                valid = true;
                return image;
            }
            finally { if (!valid) UnityEngine.Object.Destroy(image); }
        }

        static Texture2D Resize(Texture2D source)
        {
            int w = source.width, h = source.height, side = Math.Max(w, h);
            int width = Math.Max(1, (w * OutputSide + side / 2) / side);
            int height = Math.Max(1, (h * OutputSide + side / 2) / side);
            Color32[] pixels = source.GetPixels32();
            var output = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                int top = y * h / height, bottom = (y + 1) * h / height;
                for (int x = 0; x < width; x++)
                {
                    int left = x * w / width, right = (x + 1) * w / width;
                    int r = 0, g = 0, b = 0, a = 0;
                    for (int row = top; row < bottom; row++)
                        for (int i = row * w + left; i < row * w + right; i++)
                        {
                            Color32 c = pixels[i];
                            r += c.r * c.a; g += c.g * c.a; b += c.b * c.a; a += c.a;
                        }
                    if (a > 0) output[y * width + x] = new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a),
                        (byte)(a / ((bottom - top) * (right - left))));
                }
            }
            var result = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try { result.SetPixels32(output); return result; }
            catch { UnityEngine.Object.Destroy(result); throw; }
        }

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        [StructLayout(LayoutKind.Sequential)]
        struct OpenFile
        {
            public int size;
            public IntPtr owner, instance, filter, customFilter;
            public int maxCustomFilter, filterIndex;
            public IntPtr file;
            public int maxFile;
            public IntPtr fileTitle;
            public int maxFileTitle;
            public IntPtr directory, title;
            public uint flags;
            public ushort fileOffset, extensionOffset;
            public IntPtr defaultExtension, data, hook, template, reserved;
            public uint reservedSize, flagsEx;
        }

        [DllImport("comdlg32.dll", ExactSpelling = true)]
        static extern bool GetOpenFileNameW(ref OpenFile dialog);
        [DllImport("comdlg32.dll", ExactSpelling = true)]
        static extern uint CommDlgExtendedError();
        [DllImport("user32.dll", ExactSpelling = true)]
        static extern IntPtr GetActiveWindow();

        static string SelectFile(out bool cancelled)
        {
            cancelled = false;
            var dialog = new OpenFile
            {
                size = Marshal.SizeOf<OpenFile>(), owner = GetActiveWindow(), filterIndex = 1, maxFile = 32768,
                flags = 0x02000000 | 0x00100000 | 0x00080000 | 0x1000 | 0x0800 | 0x08 | 0x04
            };
            try
            {
                dialog.filter = Marshal.StringToHGlobalUni("PNG / JPEG\0*.png;*.jpg;*.jpeg\0\0");
                dialog.file = Marshal.AllocHGlobal(dialog.maxFile * 2);
                Marshal.WriteInt16(dialog.file, 0);
                if (GetOpenFileNameW(ref dialog)) return Marshal.PtrToStringUni(dialog.file);
                cancelled = CommDlgExtendedError() == 0;
                return null;
            }
            finally
            {
                Marshal.FreeHGlobal(dialog.file);
                Marshal.FreeHGlobal(dialog.filter);
            }
        }
#endif
    }
}
