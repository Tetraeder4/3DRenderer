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
    
    
    public Camera()
    {
        Position = Vector3.Zero;
        Rotation = Vector3.Zero;
        CameraUp = Vector3.UnitY;
        
        AspectRatio = 16.0f / 9.0f;
        NearPlane = 0.1f;
        FarPlane = 100.0f;
        
        OrthographicHeight = 5.0f;
        
        FieldOfView = MathF.PI / 4; //45deg in rad
    }

    public void Update(float deltaTime)
    {
        int forward = Raylib.IsKeyDown(KeyboardKey.W) ? 1 : 0;
        int back    = Raylib.IsKeyDown(KeyboardKey.S) ? 1 : 0;
        int left    = Raylib.IsKeyDown(KeyboardKey.A) ? 1 : 0;
        int right   = Raylib.IsKeyDown(KeyboardKey.D) ? 1 : 0;
        int up      = Raylib.IsKeyDown(KeyboardKey.Space) || Raylib.IsKeyDown(KeyboardKey.Q) ? 1 : 0;
        int down    = Raylib.IsKeyDown(KeyboardKey.LeftShift) || Raylib.IsKeyDown(KeyboardKey.E) ? 1 : 0;
        
        Vector3 direction = new Vector3(forward - back, left - right, up - down);
        Move(direction, deltaTime);
    }

    public void Move(Vector3 relativeDirection, float deltaTime, float speed = 1f)
    {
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