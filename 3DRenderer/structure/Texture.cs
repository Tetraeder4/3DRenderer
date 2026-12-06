using StbImageSharp;

namespace _3DRenderer.structure;

public class Texture(Vector3[,] image)
{
    public readonly int Width = image.GetLength(0);
    public readonly int Height = image.GetLength(1);
    
    public Vector3 NearestNeighborSample(float u, float v)
    {
        u -= MathF.Floor(u); //wrapping
        v -= MathF.Floor(v);
        int x = (int) MathF.Round(u * (Width - 1));
        int y = (int) MathF.Round(v * (Height - 1));
        
        return image[x, y];
    }
    
    public Vector3 BilinearSample(float u, float v)
    {
        u -= MathF.Floor(u); //wrapping
        v -= MathF.Floor(v);

        float x = u * (Width - 1);
        float y = v * (Height - 1);

        int left   = (int)MathF.Floor  (x);
        int right  = (int)MathF.Ceiling(x);
        int bottom = (int)MathF.Floor  (y);
        int top    = (int)MathF.Ceiling(y);

        float fx = x - left;
        float fy = y - bottom;

        Vector3 bottomRow = Vector3.Lerp(image[left, bottom], image[right, bottom], fx);
        Vector3 topRow    = Vector3.Lerp(image[left, top],    image[right, top],    fx);

        return Vector3.Lerp(bottomRow, topRow, fy);
    }

    
    public static Texture FromFile(string path)
    {
        return Create(lib.Directory.GetFileBytesFromPath(path));
    }

    public static Texture Create(byte[] bytes)
    {
        ImageResult image = ImageResult.FromMemory(bytes, ColorComponents.RedGreenBlue);
        
        int width = image.Width;
        int height = image.Height;
        Vector3[,] pixels = new Vector3[width, height];
        
        
        for (int y = 0; y < height; y++)
        {
            int sourceY = height - 1 - y;
            for (int x = 0; x < width; x++)
            {
                int i = (sourceY * width + x) * 3; // stride 3 because of RedGreenBlue
                pixels[x, y] = new Vector3(
                    image.Data[i] / 255f,
                    image.Data[i + 1] / 255f,
                    image.Data[i + 2] / 255f
                );
            }
        }

        return new Texture(pixels);
    }
}