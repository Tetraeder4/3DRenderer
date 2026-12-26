using _3DRenderer.shading;
using Mesh = _3DRenderer.structure.Mesh;
using Shader = Raylib_cs.Shader;

namespace _3DRenderer.program;

public static class RenderObjectBuilder
{
    
    public static RenderObject Build(string modelPath, shading.Shader? shader = null, Vector3? position = null, Vector3? rotation = null, Vector3? scale = null)
    {
        string[] lines = SplitByLine(lib.Directory.GetFileContentFromPath(modelPath));
        for (var i = 0; i < lines.Length; i++)
            lines[i] = lines[i].Trim();

        shader ??= new RandomTriangleColorShader();
        RenderObject renderObject = new RenderObject(CreateMeshFromObjLines(lines), modelPath.Split("/").Last(), shader);
        
        renderObject.Position = position ?? Vector3.Zero;
        renderObject.Rotation = rotation ?? Vector3.Zero;
        renderObject.Scale = scale ?? Vector3.One;
        
        return renderObject;
    }

    public static bool ObjLinesIncludeMtl(string[] lines, out string? mtlPath)
    {
        mtlPath = null;
        foreach (string line in lines)
        {
            if (line.StartsWith("mtllib "))
            {
                mtlPath = line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1];
                return true;
            }
        }
        return false;
    }
    
    public static Mesh CreateMeshFromObjLines(string[] objLines)
    {
        List<Vector3> allPositions = new();
        List<Vector3> allNormals = new();
        List<Vector2> allTextureCoordinates = new();
        
        List<Vertex> vertices = new();
        List<int> triangleIndices = new();
        
        Dictionary<(int position, int texCoord, int normal), int> vertexMap = new();
        

        foreach (string line in objLines)
        {
            if (line.StartsWith("v "))
            {
                string[] components = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                // check for . or , as a decimal separator
                allPositions.Add(new Vector3(
                    float.Parse(components[1], System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(components[2], System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(components[3], System.Globalization.CultureInfo.InvariantCulture)
                ));
            }
            
            else if (line.StartsWith("vn "))
            {
                string[] components = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                
                allNormals.Add(new Vector3(
                    float.Parse(components[1], System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(components[2], System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(components[3], System.Globalization.CultureInfo.InvariantCulture)
                ));
            }
            
            else if (line.StartsWith("vt "))
            {
                string[] components = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                
                allTextureCoordinates.Add(new Vector2(
                    float.Parse(components[1], System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(components[2], System.Globalization.CultureInfo.InvariantCulture)
                ));
            }
            
            else if (line.StartsWith("f "))
            {
                string[] faceIndexGroups = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                List<int> faceIndices = new();
                
                for (int i = 1; i < faceIndexGroups.Length; i++)
                {
                    string[] vertexGroup = faceIndexGroups[i].Split('/');
                    
                    int positionIndex = int.Parse(vertexGroup[0]) - 1;
                    int texCoordIndex = vertexGroup.Length > 1 && vertexGroup[1] != "" ? int.Parse(vertexGroup[1]) - 1 : -1;
                    int normalIndex = vertexGroup.Length > 2 && vertexGroup[2] != "" ? int.Parse(vertexGroup[2]) - 1 : -1;

                    var key = (positionIndex, texCoordIndex, normalIndex);

                    if (!vertexMap.TryGetValue(key, out int index)) //add if new vertex
                    {
                        index = vertices.Count;

                        vertices.Add(new Vertex(
                            allPositions[positionIndex],
                            normalIndex >= 0 ? allNormals[normalIndex] : null,
                            texCoordIndex >= 0 ? allTextureCoordinates[texCoordIndex] : null
                        ));

                        vertexMap.Add(key, index);
                    }

                    faceIndices.Add(index);
                }
                
                // triangulate polygon with triangle fan
                for (int i = 1; i < faceIndices.Count - 1; i++)
                {
                    triangleIndices.Add(faceIndices[0]);
                    triangleIndices.Add(faceIndices[i]);
                    triangleIndices.Add(faceIndices[i + 1]);
                }
            }
        }
        return new Mesh(vertices.ToArray(), triangleIndices.ToArray());
    }

    private static string[] SplitByLine(string input)
     {
         return input.Split(["\r\n", "\n"], StringSplitOptions.None);
     }

    
}