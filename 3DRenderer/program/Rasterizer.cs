namespace _3DRenderer.program;


public static class Rasterizer
{
    public static RenderTarget<Vector3> Render(Scene scene, RenderTarget<Vector3> target)
    {
        target.Clear();
        ClipScene clipScene = SceneTransforms.TransformToClipSpace(scene);
        clipScene = SutherlandHodgman.ClipFrustum(clipScene);
        Rasterize(clipScene, target);
        return target;
    }

    public static RenderTarget<Vector3> Rasterize(ClipScene clipScene, RenderTarget<Vector3> target)
    {
        foreach (ClipRenderObject renderObject in clipScene.Objects)
        {
            for (int i = 0; i < renderObject.TriangleIndices.Length - 2; i += 3)
            {
                ClipVertex vertexA = renderObject.Vertices[renderObject.TriangleIndices[i]];
                ClipVertex vertexB = renderObject.Vertices[renderObject.TriangleIndices[i + 1]];
                ClipVertex vertexC = renderObject.Vertices[renderObject.TriangleIndices[i + 2]];

                ScreenVertex screenA = SceneTransforms.ToScreenVertex(vertexA, target.Width, target.Height);
                ScreenVertex screenB = SceneTransforms.ToScreenVertex(vertexB, target.Width, target.Height);
                ScreenVertex screenC = SceneTransforms.ToScreenVertex(vertexC, target.Width, target.Height);

                float area = EdgeFunction(screenA.Position, screenB.Position, screenC.Position);
                if (area < 0) continue; //backface culling
                
                int startX = (int)MathF.Floor(Min(screenA.Position.X, screenB.Position.X, screenC.Position.X));
                int startY = (int)MathF.Floor(Min(screenA.Position.Y, screenB.Position.Y, screenC.Position.Y));
                int endX = (int)MathF.Ceiling(Max(screenA.Position.X, screenB.Position.X, screenC.Position.X));
                int endY = (int)MathF.Ceiling(Max(screenA.Position.Y, screenB.Position.Y, screenC.Position.Y));
                
                startX = Math.Max(startX, 0);
                startY = Math.Max(startY, 0);
                endX   = Math.Min(endX, target.Width);
                endY   = Math.Min(endY, target.Height);

                for (int y = startY; y < endY; y++) // bounding box checks
                {
                    for (int x = startX; x < endX; x++)
                    {
                        if (PointInTriangle(screenA.Position, screenB.Position, screenC.Position, new Vector2(x, y),
                                out Vector3 barycentricWeights))
                        {
                            //interpolate Vertex Depths
                            Vector3 depths = new(screenA.Depth, screenB.Depth, screenC.Depth);
                            float pixelDepth = Vector3.Dot(depths, barycentricWeights);

                            if (pixelDepth > target.DepthBuffer[x, y]) continue;

                            Vector3 clipW = new Vector3(vertexA.Position.W, vertexB.Position.W, vertexC.Position.W);
                            Vector3 reciprocalW = Vector3.One / clipW;
                            
                            Vector2? texCoord = Interpolate.PerspectiveCorrect(vertexA.TexCoord, vertexB.TexCoord, vertexC.TexCoord, barycentricWeights, reciprocalW);
                            Vector3? normal = Interpolate.PerspectiveCorrect(vertexA.Normal, vertexB.Normal, vertexC.Normal, barycentricWeights, reciprocalW);
                            normal = normal == null ? null : Vector3.Normalize(normal.Value); // normalize after interpolating


                            float viewDepth = Vector3.Dot(barycentricWeights, reciprocalW);
                            
                            target.DepthBuffer[x, y] = pixelDepth;
                            target.ColorBuffer[x, y] = renderObject.Shader.FragmentColor(
                                new Vector2(x, y), texCoord, normal, viewDepth, i / 3);
                        }
                    }
                }
            }
        }

        return target;
    }

    private static float Min(float a, float b, float c)
    {
        if (a < b && a < c) return a;
        if (b < c) return b;
        return c;
    }
    
    private static float Max(float a, float b, float c)
    {
        if (a > b && a > c) return a;
        if (b > c) return b;
        return c;
    }
    
    public static bool PointInTriangle(Vector2 a, Vector2 b, Vector2 c, Vector2 p, out Vector3 barycentricCoords)
    {
        // check if point is on the same side of every line
        float areaAbp = EdgeFunction(a, b, p);
        float areaBcp = EdgeFunction(b, c, p);
        float areaCap = EdgeFunction(c, a, p);

        bool hasNeg = (areaAbp < 0) || (areaBcp < 0) || (areaCap < 0);
        bool hasPos = (areaAbp > 0) || (areaBcp > 0) || (areaCap > 0);
        
        //calculate normalized baricentric coordinates
        float totalArea = areaAbp + areaBcp + areaCap;
        
        if (totalArea == 0 || !float.IsFinite(totalArea))
        {
            barycentricCoords = Vector3.Zero;
            return false;
        }
        
        barycentricCoords = new(
            areaBcp / totalArea,
            areaCap / totalArea,
            areaAbp / totalArea
            );
        
        return !(hasNeg && hasPos);
    }
        
    public static float EdgeFunction(Vector2 a, Vector2 b, Vector2 p)
    {
        return (p.X - a.X) * (b.Y - a.Y) - (p.Y - a.Y) * (b.X - a.X); // =signed determinant of 2x2 mat
    }
}