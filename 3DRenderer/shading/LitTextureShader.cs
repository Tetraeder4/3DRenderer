namespace _3DRenderer.shading;


public class LitTextureShader(Texture texture, Vector3? sunDirection = null) : Shader
{
    public Texture Texture = texture;
    public Vector3 SunDirection = Vector3.Normalize(sunDirection ?? new Vector3(0, 1, 0));
    public override Vector3 FragmentColor(Vector2 pixelCoord, Vector2? texCoord, Vector3? normal, float depth, int triangleIndex)
    {
        float sunIntensity = normal is null ? 0.0f : (Vector3.Dot(SunDirection, normal.Value) + 1) / 2; // sunlight
        float brightness = sunIntensity * 0.8f + 0.2f; //ambient light
        
        Vector3 pixelColor = texCoord is null ?
            new Vector3(1, 0, 1) : //magenta for missing texCoord
            Texture.BilinearSample(texCoord.Value.X, texCoord.Value.Y);

        return pixelColor * brightness;
    }
}
