#:package System.Drawing.Common@10.0.1

using System.Drawing;


string[] images = [@"t:\My Drive\teaching\kindergarten\flashcard pictures\sad-boy.png"];

foreach (var imagePath in images)
{
    CreateSilhouetteImage(imagePath);
}



static void CreateSilhouetteImage(string imagePath)
{
    using Bitmap original = new Bitmap(imagePath);
    using Bitmap silhouette = GetSilhouette(original);
    string silhouettePath = Path.Combine(
        Path.GetDirectoryName(imagePath)!,
        Path.GetFileNameWithoutExtension(imagePath) + "-s.png"
    );
    silhouette.Save(silhouettePath, System.Drawing.Imaging.ImageFormat.Png);
}

static Bitmap GetSilhouette(Bitmap original)
{
    Bitmap silhouette = new Bitmap(original.Width, original.Height);

    for (int y = 0; y < original.Height; y++)
    {
        for (int x = 0; x < original.Width; x++)
        {
            Color pixelColor = original.GetPixel(x, y);
            if (pixelColor.A > 0 && pixelColor.R < 250 && pixelColor.G < 250 && pixelColor.B < 250)
            {
                silhouette.SetPixel(x, y, Color.Black);
            }
            else
            {
                silhouette.SetPixel(x, y, Color.Transparent);
            }
        }
    }
    return silhouette;
}