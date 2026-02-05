using System;

namespace SilkNet2DEngine.Scences;

/// <summary>
/// Scene with different 3D shapes: pyramids and diamonds
/// </summary>
public class ShapesScene : IScene
{
    private float _time;
    private Mesh3D _pyramidMesh = null!;
    private Mesh3D _diamondMesh = null!;
    
    // FPS tracking
    private int _frameCount;
    private double _fpsTimer;
    private int _currentFps;

    public void Initialize()
    {
        _time = 0f;
        _pyramidMesh = Mesh3D.CreatePyramid(2.0f);
        _diamondMesh = Mesh3D.CreateDiamond(2.0f);
        _frameCount = 0;
        _fpsTimer = 0;
        _currentFps = 0;
    }

    public void Update(double deltaTime)
    {
        // Update time
        _time += (float)deltaTime;
        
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
        // Clear to dark purple background
        renderer2D.Clear(0xFF331133);
        
        // Draw pyramids on the left side
        renderer3D.DrawMesh(
            _pyramidMesh,
            new Vec3(-4, 2, 0),
            new Vec3(_time * 0.5f, _time * 0.8f, _time * 0.3f),
            1.0f,
            0xFF00FFFF // Yellow
        );
        
        renderer3D.DrawMesh(
            _pyramidMesh,
            new Vec3(-4, -2, 0),
            new Vec3(_time * 0.3f, _time * 0.6f, _time * 0.9f),
            0.8f,
            0xFFFF00FF // Magenta
        );
        
        // Draw diamonds on the right side
        renderer3D.DrawMesh(
            _diamondMesh,
            new Vec3(4, 2, 0),
            new Vec3(_time * 0.7f, _time * 0.4f, _time * 0.5f),
            1.0f,
            0xFF00FFFF // Cyan
        );
        
        renderer3D.DrawMesh(
            _diamondMesh,
            new Vec3(4, -2, 0),
            new Vec3(_time * 0.4f, _time * 1.0f, _time * 0.2f),
            0.8f,
            0xFFFFFF00 // Yellow-cyan
        );
        
        // Center rotating shape - alternates between pyramid and diamond
        bool usePyramid = ((int)_time) % 4 < 2;
        renderer3D.DrawMesh(
            usePyramid ? _pyramidMesh : _diamondMesh,
            new Vec3(0, 0, 0),
            new Vec3(_time * 0.9f, _time * 0.9f, _time * 0.9f),
            1.2f,
            0xFFFFFFFF // White
        );
        
        // Draw scene info
        renderer2D.DrawText(10, 10, $"FPS: {_currentFps}", 0xFF00FF00);
        renderer2D.DrawText(10, 20, "SHAPES SCENE", 0xFFFFFFFF);
    }

    public void OnResize(int width, int height)
    {
        // Nothing specific needed for this scene
    }
}
