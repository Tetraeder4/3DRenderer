namespace _3DRenderer.shading;

public class NormalShader : Shader
{
    public override Vector3 FragmentColor(Vector2 pixelCoord, Vector2? texCoord, Vector3? normal, float depth, int triangleIndex)
    {
        return (normal ?? normal!.Value);
    }
}