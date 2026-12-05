using System.Runtime.CompilerServices;

namespace _3DRenderer.structure;

public class Camera
{
    public Vector3 Position { get; set; }
    public Vector3 Rotation { get; set; }
    private Vector3 CameraUp { get; set; }
    
    public float AspectRatio { get; set; }
    public float NearPlane { get; set; }
    public float FarPlane { get; set; }
    public float FieldOfView { get; set; }
    
    public float OrthographicHeight { get; set; }
    
    public bool IsBeingControled { get; set; }
    
    
    public Camera()
    {
        Position = Vector3.Zero;
        Rotation = Vector3.Zero;
        CameraUp = Vector3.UnitY;
        
        AspectRatio = 16.0f / 9.0f;
        NearPlane = 0.1f;
        FarPlane = 100.0f;
        FieldOfView = MathF.PI / 3f; //60 deg in rad
        
        OrthographicHeight = 5.0f;
        IsBeingControled = false;
    }

    public void Update(float deltaTime)
    {
        if (IsBeingControled)
        {
            Move(deltaTime);
            Rotate(Raylib.GetMouseDelta());
        }
    }

    public void Move(float deltaTime, float speed = 3f)
    {
        int inputForward = Raylib.IsKeyDown(KeyboardKey.W) ? 1 : 0;
        int inputBack    = Raylib.IsKeyDown(KeyboardKey.S) ? 1 : 0;
        int inputLeft    = Raylib.IsKeyDown(KeyboardKey.A) ? 1 : 0;
        int inputRight   = Raylib.IsKeyDown(KeyboardKey.D) ? 1 : 0;
        int inputUp      = Raylib.IsKeyDown(KeyboardKey.Space) || Raylib.IsKeyDown(KeyboardKey.Q) ? 1 : 0;
        int inputDown    = Raylib.IsKeyDown(KeyboardKey.LeftShift) || Raylib.IsKeyDown(KeyboardKey.E) ? 1 : 0;
        
        Vector3 relativeDirection = new Vector3(
            inputForward - inputBack, 
            inputLeft - inputRight, 
            inputUp - inputDown);
        
        Matrix4x4 rotationMatrix = Matrix4x4.CreateFromYawPitchRoll(Rotation.Y, Rotation.X, Rotation.Z);
        Vector3 up = CameraUp;
        Vector3 forward = Vector3.Transform(Vector3.UnitZ, rotationMatrix);
        Vector3 sideward = Vector3.Cross(CameraUp, forward);
        
        Vector3 direction = 
              relativeDirection.X * forward
            + relativeDirection.Y * sideward
            + relativeDirection.Z * up;
        
        if (direction != Vector3.Zero)
        {
            Position += Vector3.Normalize(direction) * speed * deltaTime;
        }
    }

    public void Rotate(Vector2 mouseDelta, float sensitivity = 0.0025f)
    {
        Vector3 rotation = Rotation;
        mouseDelta *= sensitivity;
        
        rotation.X += mouseDelta.Y;
        rotation.Y -= mouseDelta.X;
        rotation.X = Math.Clamp(rotation.X, -1.55f, 1.55f); // +-89 degree
        
        Rotation = rotation;
    }

    public Matrix4x4 GetPerspectiveProjectionMatrix()
    {
        return Matrix4x4.CreatePerspectiveFieldOfView(FieldOfView, AspectRatio, NearPlane, FarPlane);
    }

    public Matrix4x4 GetOrthographicProjectionMatrix()
    {
        float height = OrthographicHeight;
        float width = height * AspectRatio;

        return Matrix4x4.CreateOrthographic(width, height, NearPlane, FarPlane);
    }
    
    public Matrix4x4 GetViewMatrix()
    {
        Matrix4x4 rotationMatrix = Matrix4x4.CreateFromYawPitchRoll(Rotation.Y, Rotation.X, Rotation.Z);
        Vector3 forward = Vector3.Transform(Vector3.UnitZ, rotationMatrix);
        Vector3 up = Vector3.Transform(CameraUp, rotationMatrix);
        
        return Matrix4x4.CreateLookAt(Position, Position + forward, up);
    }
}