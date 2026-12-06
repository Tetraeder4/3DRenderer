namespace _3DRenderer.lib;

public static class Interpolate
{
    public static Vector2? PerspectiveCorrect(Vector2? a, Vector2? b, Vector2? c, Vector3 weights, Vector3 clipW)
    {
        return a.HasValue && b.HasValue && c.HasValue
            ? PerspectiveCorrect(a.Value, b.Value, c.Value, weights, clipW)
            : null;
    }
    public static Vector2 PerspectiveCorrect(Vector2 a, Vector2 b, Vector2 c, Vector3 weights, Vector3 clipW)
    {
        Vector3 reciprocalW = Vector3.One / clipW;
        
        float q = Vector3.Dot(weights, reciprocalW);
        
        return (weights.X * a * reciprocalW.X +
                weights.Y * b * reciprocalW.Y +
                weights.Z * c * reciprocalW.Z) 
               / q;
    }
    
    public static Vector3? PerspectiveCorrect(Vector3? a, Vector3? b, Vector3? c, Vector3 weights, Vector3 reciprocalW)
    {
        return a.HasValue && b.HasValue && c.HasValue
            ? PerspectiveCorrect(a.Value, b.Value, c.Value, weights, reciprocalW)
            : null;
    }
    
    public static Vector3 PerspectiveCorrect(Vector3 a, Vector3 b, Vector3 c, Vector3 weights, Vector3 reciprocalW)
    {
        float q = Vector3.Dot(weights, reciprocalW);
        
        return (weights.X * a * reciprocalW.X +
                weights.Y * b * reciprocalW.Y +
                weights.Z * c * reciprocalW.Z) 
               / q;
    }

    public static ClipVertex ClipVertices(ClipVertex a, ClipVertex b, float t)
    {
        Vector4 interpolatedPosition = Vector4.Lerp(a.Position, b.Position, t);
        
        Vector3? interpolatedNormal = a.Normal.HasValue && b.Normal.HasValue 
            ? Vector3.Lerp(a.Normal!.Value, b.Normal!.Value, t)
            : null;
        
        Vector2? interpolatedTexCoord = a.TexCoord.HasValue && b.TexCoord.HasValue 
            ? Vector2.Lerp(a.TexCoord!.Value, b.TexCoord!.Value, t)
            : null;

        return new ClipVertex(interpolatedPosition, interpolatedNormal, interpolatedTexCoord);
    }
    
    public static float Linear(float a, float b, float c, Vector3 weights) // affine
    {
        return Vector3.Dot(new Vector3(a, b, c), weights );
    }
}
