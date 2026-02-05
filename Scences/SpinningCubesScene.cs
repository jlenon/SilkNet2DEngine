using System;

namespace SilkNet2DEngine.Scences;

/// <summary>
/// Scene with 5 spinning cubes in different colors and positions
/// </summary>
public class SpinningCubesScene : IScene
{
    private float _rotationAngle;
    private Mesh3D _cubeMesh = null!;
    
    // FPS tracking
    private int _frameCount;
    private double _fpsTimer;
    private int _currentFps;

    public void Initialize()
    {
        _rotationAngle = 0f;
        _cubeMesh = Mesh3D.CreateCube(2.0f);
        Console.WriteLine($"Cube mesh has {_cubeMesh.Triangles.Length} triangles");
        Console.WriteLine($"Backface culling enabled: {_cubeMesh.EnableBackfaceCulling}");
        _frameCount = 0;
        _fpsTimer = 0;
        _currentFps = 0;
    }

    public void Update(double deltaTime)
    {
        // Update rotation angle
        _rotationAngle += (float)deltaTime;
        
        // Update FPS counter
        _frameCount++;
        _fpsTimer += deltaTime;
        if (_fpsTimer >= 1.0)
        {
            _currentFps = _frameCount;
            _frameCount = 0;
            _fpsTimer -= 1.0;
            Console.WriteLine($"FPS: {_currentFps}");
        }
    }

    public void Render(Renderer2D renderer2D, Renderer3D renderer3D)
    {
        // Clear to dark blue background
        renderer2D.Clear(0xFF332211);
        
        // Draw multiple spinning cubes in different positions and colors
        
        // Center cube (white) - large
        renderer3D.DrawMesh(
            _cubeMesh,
            new Vec3(0, 0, 0),
            new Vec3(_rotationAngle * 0.7f, _rotationAngle, _rotationAngle * 0.5f),
            1.0f,
            0xFFFFFFFF
        );
        
        // Left cube (red) - medium
        renderer3D.DrawMesh(
            _cubeMesh,
            new Vec3(-3.5f, 0, 0),
            new Vec3(_rotationAngle * 0.5f, _rotationAngle * 1.2f, _rotationAngle * 0.3f),
            0.8f,
            0xFF0000FF
        );
        
        // Right cube (green) - medium
        renderer3D.DrawMesh(
            _cubeMesh,
            new Vec3(3.5f, 0, 0),
            new Vec3(_rotationAngle * 0.3f, _rotationAngle * 0.8f, _rotationAngle * 0.6f),
            0.8f,
            0xFF00FF00
        );
        
        // Top cube (blue) - small
        renderer3D.DrawMesh(
            _cubeMesh,
            new Vec3(0, 3.0f, 0),
            new Vec3(_rotationAngle, _rotationAngle * 0.5f, _rotationAngle * 0.7f),
            0.6f,
            0xFFFF0000
        );
        
        // Bottom cube (yellow) - small
        renderer3D.DrawMesh(
            _cubeMesh,
            new Vec3(0, -3.0f, 0),
            new Vec3(_rotationAngle * 0.6f, _rotationAngle * 0.9f, _rotationAngle),
            0.6f,
            0xFF00FFFF
        );
        
        // Draw FPS counter
        renderer2D.DrawText(10, 10, $"FPS: {_currentFps}", 0xFF00FF00);
        renderer2D.DrawText(10, 30, $"Backface Culling: {_cubeMesh.EnableBackfaceCulling}", 0xFF00FF00);
    }

    public void OnResize(int width, int height)
    {
        // Nothing specific needed for this scene
    }
}
