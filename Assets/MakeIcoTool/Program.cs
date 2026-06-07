using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

var srcPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "icon.png");
var outPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "icon.ico");
srcPath = Path.GetFullPath(srcPath);
outPath = Path.GetFullPath(outPath);

Console.WriteLine($"src: {srcPath}");
Console.WriteLine($"out: {outPath}");

if (!File.Exists(srcPath))
{
    Console.Error.WriteLine("Missing icon.png");
    return 1;
}

int[] sizes = { 16, 32, 48, 64, 128, 256 };
var images = new List<byte[]>();

using (var src = Image.FromFile(srcPath))
{
    foreach (var s in sizes)
    {
        using var bmp = new Bitmap(s, s);
        using (var g = Graphics.FromImage(bmp))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(src, 0, 0, s, s);
        }
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        images.Add(ms.ToArray());
    }
}

using var fs = File.Create(outPath);
using var bw = new BinaryWriter(fs);

bw.Write((ushort)0);
bw.Write((ushort)1);
bw.Write((ushort)images.Count);

int offset = 6 + (16 * images.Count);
for (int i = 0; i < images.Count; i++)
{
    int s = sizes[i];
    bw.Write((byte)(s >= 256 ? 0 : s));
    bw.Write((byte)(s >= 256 ? 0 : s));
    bw.Write((byte)0);
    bw.Write((byte)0);
    bw.Write((ushort)1);
    bw.Write((ushort)32);
    bw.Write((uint)images[i].Length);
    bw.Write((uint)offset);
    offset += images[i].Length;
}
foreach (var img in images) bw.Write(img);

bw.Flush();
Console.WriteLine($"Wrote {new FileInfo(outPath).Length:N0} bytes -> {outPath}");
return 0;
