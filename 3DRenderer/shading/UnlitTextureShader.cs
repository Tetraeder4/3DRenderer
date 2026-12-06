namespace _3DRenderer.shading;

public class UnlitTextureShader(Texture texture) : Shader
{
    public Texture Texture = texture;
    public override Vector3 FragmentColor(Vector2 pixelCoord, Vector2? texCoord, Vector3? normal, float depth, int triangleIndex)
    {
        return texCoord is null ?
            new Vector3(1, 0, 1) : //magenta for missing texCoord
            Texture.NearestNeighborSample(texCoord.Value.X, texCoord.Value.Y);
    }
}
