using System;
using System.IO;
using System.IO.Compression;

namespace Tomorrow
{
    static class ArtworkImage
    {
        const int Header = 0x49484452, Palette = 0x504c5445, Transparency = 0x74524e53;
        const int Data = 0x49444154, End = 0x49454e44, Animation = 0x6163544c;
        static readonly uint[] Crc = BuildCrc();

        internal static byte[] Filter(byte[] input, bool png, out int width, out int height)
        {
            width = height = 0;
            if (input == null || input.Length < 16) return null;
            using var output = new MemoryStream(input, true);
            bool valid = png ? Png(input, output, ref width, ref height) : Jpeg(input, output, ref width, ref height);
            if (!valid || width <= 0 || height <= 0) return null;
            if (output.Position != input.Length) Array.Resize(ref input, (int)output.Position);
            return input;
        }

        static int U16(byte[] bytes, int at) => (bytes[at] << 8) | bytes[at + 1];
        static int I32(byte[] bytes, int at) => (U16(bytes, at) << 16) | U16(bytes, at + 2);

        static uint[] BuildCrc()
        {
            var table = new uint[256];
            for (uint i = 0; i < table.Length; i++)
            {
                uint value = i;
                for (int bit = 0; bit < 8; bit++) value = (value >> 1) ^ ((value & 1) == 0 ? 0u : 0xedb88320u);
                table[i] = value;
            }
            return table;
        }

        static bool Png(byte[] b, MemoryStream output, ref int width, ref int height)
        {
            if ((uint)I32(b, 0) != 0x89504e47 || I32(b, 4) != 0x0d0a1a0a) return false;
            output.Write(b, 0, 8);
            int color = -1, depth = 0, palette = 0, pixels = 0, offset = 8;
            bool alpha = false, endedData = false;
            for (int chunks = 0; chunks < 8192 && offset <= b.Length - 12; chunks++)
            {
                int length = I32(b, offset), kind = I32(b, offset + 4), start = offset + 8;
                if (length < 0 || length > b.Length - start - 4 || (chunks == 0) != (kind == Header)) return false;
                int end = start + length;
                uint crc = uint.MaxValue;
                for (int i = offset + 4; i < end; i++) crc = (crc >> 8) ^ Crc[(crc ^ b[i]) & 255];
                if (~crc != (uint)I32(b, end)) return false;
                if (pixels > 0 && kind != Data) endedData = true;
                bool keep = true;
                switch (kind)
                {
                    case Header:
                        if (length != 13 || b[start + 10] != 0 || b[start + 11] != 0 || b[start + 12] > 1) return false;
                        width = I32(b, start); height = I32(b, start + 4);
                        depth = b[start + 8]; color = b[start + 9];
                        if (color != 0 && color != 2 && color != 3 && color != 4 && color != 6) return false;
                        if (depth != 8 && !(depth == 16 && color != 3) &&
                            !((color == 0 || color == 3) && (depth == 1 || depth == 2 || depth == 4))) return false;
                        break;
                    case Palette:
                        if (pixels != 0 || palette != 0 || alpha || color == 0 || color == 4 || length < 3 || length > 768 || length % 3 != 0) return false;
                        palette = length / 3;
                        if (color == 3 && palette > (1 << depth)) return false;
                        break;
                    case Transparency:
                        if (alpha || pixels != 0 || !(color == 0 && length == 2 || color == 2 && length == 6 ||
                            color == 3 && length > 0 && length <= palette)) return false;
                        alpha = true;
                        break;
                    case Data:
                        if (endedData || color == 3 && palette == 0) return false;
                        pixels += length;
                        break;
                    case End:
                        if (pixels == 0 || length != 0 || end + 4 != b.Length) return false;
                        output.Write(b, offset, 12);
                        return true;
                    default:
                        if (kind == Animation || (kind & 0x20000000) == 0) return false;
                        keep = false;
                        break;
                }
                if (keep) output.Write(b, offset, length + 12);
                offset = end + 4;
            }
            return false;
        }

        internal static bool ValidPngPayload(byte[] png, int width, int height)
        {
            int first = 8;
            while (I32(png, first + 4) != Data) first += I32(png, first) + 12;
            int size = I32(png, first), next = first + 12 + size;
            using var packed = new MemoryStream();
            if (I32(png, next + 4) == Data)
            {
                packed.Capacity = png.Length - first;
                for (int p = first; I32(png, p + 4) == Data; p += I32(png, p) + 12)
                    packed.Write(png, p + 8, I32(png, p));
                size = (int)packed.Length;
            }
            byte[] data = packed.Length == 0 ? png : packed.GetBuffer();
            int start = packed.Length == 0 ? first + 8 : 0;
            if (size <= 6 || (data[start] & 15) != 8 || data[start] > 0x78 || (data[start + 1] & 32) != 0 || U16(data, start) % 31 != 0) return false;
            int channels = png[25] == 6 ? 4 : png[25] == 2 ? 3 : png[25] == 4 ? 2 : 1;
            int bits = png[24] * channels;
            int expected = png[28] == 0 ? Pass(width, height, bits, 0, 0, 1, 1) :
                Pass(width, height, bits, 0, 0, 8, 8) + Pass(width, height, bits, 4, 0, 8, 8) +
                Pass(width, height, bits, 0, 4, 4, 8) + Pass(width, height, bits, 2, 0, 4, 4) +
                Pass(width, height, bits, 0, 2, 2, 4) + Pass(width, height, bits, 1, 0, 2, 2) +
                Pass(width, height, bits, 0, 1, 1, 2);
            using var source = new MemoryStream(data, start + 2, size - 6, false);
            using var decoder = new DeflateStream(source, CompressionMode.Decompress);
            byte[] buffer = new byte[32768];
            while (expected >= 0)
            {
                int n = decoder.Read(buffer, 0, Math.Min(expected + 1, buffer.Length));
                if (n == 0) return expected == 0;
                expected -= n;
            }
            return false;
        }

        static int Pass(int width, int height, int bits, int x, int y, int dx, int dy)
        {
            if (width <= x || height <= y) return 0;
            int columns = (width - x + dx - 1) / dx, rows = (height - y + dy - 1) / dy;
            return ((columns * bits + 7) / 8 + 1) * rows;
        }

        static bool Jpeg(byte[] b, MemoryStream output, ref int width, ref int height)
        {
            if (U16(b, 0) != 0xffd8) return false;
            output.Write(b, 0, 2);
            int p = 2, scans = 0, components = 0;
            for (int markers = 0; markers < 2048 && p < b.Length; markers++)
            {
                if (b[p++] != 255) return false;
                while (p < b.Length && b[p] == 255) p++;
                if (p >= b.Length) return false;
                int marker = b[p++];
                if (marker == 0xd9)
                {
                    output.Write(b, p - 2, 2);
                    return scans > 0 && p == b.Length;
                }
                if (p > b.Length - 2) return false;
                int size = U16(b, p);
                if (size < 2 || size > b.Length - p) return false;
                if (marker == 0xfe || marker >= 0xe0 && marker <= 0xef)
                {
                    p += size;
                    continue;
                }
                switch (marker)
                {
                    case 0xc0:
                    case 0xc1:
                    case 0xc2:
                        if (components != 0 || size < 11 || b[p + 2] != 8) return false;
                        height = U16(b, p + 3); width = U16(b, p + 5);
                        components = b[p + 7];
                        if ((components != 1 && components != 3) || size != 8 + 3 * components) return false;
                        int blocks = 0;
                        for (int i = 0; i < components; i++)
                        {
                            int factors = b[p + 9 + 3 * i], x = factors >> 4, y = factors & 15;
                            if (x < 1 || x > 4 || y < 1 || y > 4) return false;
                            blocks += x * y;
                        }
                        if (blocks > 10) return false;
                        break;
                    case 0xda:
                        if (components == 0 || ++scans > 32 || size < 8 || b[p + 2] < 1 || b[p + 2] > components || size != 6 + 2 * b[p + 2]) return false;
                        break;
                    case 0xc4:
                    case 0xdb:
                    case 0xdd:
                        break;
                    default: return false;
                }
                output.Write(b, p - 2, size + 2);
                p += size;
                if (marker != 0xda) continue;
                int start = p;
                while (p < b.Length - 1)
                {
                    if (b[p] != 255) { p++; continue; }
                    int next = b[p + 1];
                    if (next != 0 && (next < 0xd0 || next > 0xd7)) break;
                    p += 2;
                }
                if (start == p) return false;
                output.Write(b, start, p - start);
            }
            return false;
        }
    }
}
