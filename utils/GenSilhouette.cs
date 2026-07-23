#:package SixLabors.ImageSharp@3.1.12

using System.Text.RegularExpressions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

var flstring = @"t:\My Drive\teaching\kindergarten\july\week 4\muskox.jpg t:\My Drive\teaching\kindergarten\july\week 4\narwhal.jpg t:\My Drive\teaching\kindergarten\july\week 4\orca.jpg t:\My Drive\teaching\kindergarten\july\week 4\puffin.jpg t:\My Drive\teaching\kindergarten\july\week 4\seal.jpg";

var paths = Regex.Split(flstring, @" (?=[a-zA-Z]\:\\)");

foreach (var imagePath in paths)
{
    CreateSilhouetteImage(imagePath, new Rgba32(135, 135, 135, 255));
}

static void CreateSilhouetteImage(string imagePath, Rgba32 color)
{
    using Image<Rgba32> original = Image.Load<Rgba32>(imagePath);
    using Image<Rgba32> silhouette = GetSilhouette(original, color);
    string silhouettePath = Path.Combine(
        Path.GetDirectoryName(imagePath)!,
        Path.GetFileNameWithoutExtension(imagePath) + "-s.png"
    );
    silhouette.Save(silhouettePath);
}


static Image<Rgba32> GetSilhouette(Image<Rgba32> image, Rgba32 color)
{
    var silhouette = new Image<Rgba32>(image.Width, image.Height, color);
    var bg = new Rgba32(0, 0, 0, 0);

    var floodFillStack = new Stack<(int x, int y)>(
        [..Enumerable.Range(0, image.Width).Select(x => (x, 0)),
        ..Enumerable.Range(0, image.Width).Select(x => (x, image.Height - 1)),
        ..Enumerable.Range(0, image.Height).Select(y => (0, y)),
        ..Enumerable.Range(0, image.Height).Select(y => (image.Width - 1, y))]
    );
    while (floodFillStack.Count > 0)
    {
        var (x, y) = floodFillStack.Pop();

        if (x < 0 || x >= image.Width || y < 0 || y >= image.Height) continue;
        if (silhouette[x, y].A == 0) continue; // already processed
        if (image[x, y].A > 0 && (image[x, y].R < 250 || image[x, y].G < 250 || image[x, y].B < 250)) continue; // not background

        silhouette[x, y] = bg;
        floodFillStack.Push((x + 1, y));
        floodFillStack.Push((x - 1, y));
        floodFillStack.Push((x, y + 1));
        floodFillStack.Push((x, y - 1));
    }
    return silhouette;
}
