namespace _3DRenderer.program;

public static class Clipping
{
    public static ClipScene SutherlandHodgman(ClipScene clipScene)
    {
        List<Func<Vector4, float>> planes = new()
        {
            p => p.Z,     // near
            //p => p.W - p.Z,    // far
            //p => p.X + p.W,    // left
            //p => p.W - p.X,    // right
            //p => p.Y + p.W,    // bottom
            //p => p.W - p.Y,    // top
        };
    
        List<ClipRenderObject> clippedObjects = new(clipScene.Objects.Length);
    
        foreach (ClipRenderObject renderObject in clipScene.Objects)
        {
            List<ClipVertex> clippedVertices = [];
            List<int> clippedIndices = [];
            ReadOnlySpan<int> triangleIndices = renderObject.TriangleIndices;
    
            for (int i = 0; i + 2 < triangleIndices.Length; i += 3)
            {
                ClipVertex a = renderObject.Vertices[triangleIndices[i]];
                ClipVertex b = renderObject.Vertices[triangleIndices[i + 1]];
                ClipVertex c = renderObject.Vertices[triangleIndices[i + 2]];
    
                //skip if triangle inside every plane
                bool allInside = true;
                foreach (Func<Vector4, float> plane in planes)
                {
                    if (plane(a.Position) < 0 || plane(b.Position) < 0 || plane(c.Position) < 0)
                    {
                        allInside = false;
                        break;
                    }
                }
                if (allInside)
                {
                    EmitTriangle(clippedVertices, clippedIndices, a, b, c);
                    continue;
                }
    
                List<ClipVertex> polygon = [a, b, c];
                foreach (Func<Vector4, float> plane in planes)
                {
                    if (polygon.Count == 0) break;
                    polygon = ClipPolygonAgainstPlane(polygon, plane);
                }
    
                for (int k = 1; k + 1 < polygon.Count; k++) // fan triangulate
                    EmitTriangle(clippedVertices, clippedIndices, polygon[0], polygon[k], polygon[k + 1]);
            }
    
            clippedObjects.Add(new ClipRenderObject(clippedVertices.ToArray(), clippedIndices.ToArray(), renderObject.Shader));
        }
    
        return new ClipScene(clippedObjects.ToArray());
    }
    
    private static void EmitTriangle(List<ClipVertex> vertices, List<int> indices, ClipVertex a, ClipVertex b, ClipVertex c)
    {
        int baseIndex = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        indices.Add(baseIndex);
        indices.Add(baseIndex + 1);
        indices.Add(baseIndex + 2);
    }
    
    private static List<ClipVertex> ClipPolygonAgainstPlane(List<ClipVertex> polygon, Func<Vector4, float> plane)
    {
        List<ClipVertex> result = new(polygon.Count + 1);
    
        for (int i = 0; i < polygon.Count; i++)
        {
            ClipVertex current = polygon[i];
            ClipVertex next = polygon[(i + 1) % polygon.Count]; //wrap to close polygon
    
            float dCurrent = plane(current.Position);
            float dNext = plane(next.Position);
            bool currentInside = dCurrent >= 0;
            bool nextInside = dNext >= 0;
    
            if (currentInside)
                result.Add(current);
    
            if (currentInside != nextInside) //edge crosses plane
                result.Add(Interpolate.ClipVertices(current, next, dCurrent / (dCurrent - dNext)));
        }
    
        return result;
    }
}