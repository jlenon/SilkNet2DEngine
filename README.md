# Silk.NET 3D Engine - Refactored Architecture

A CPU-side software renderer using Silk.NET and Direct3D 11, now with a clean, modular architecture that makes it easy to create and swap different 3D scenes.

## 🏗️ Architecture Overview

### Core Components

#### **Vec3.cs** - 3D Vector Math
- 3D vector structure with X, Y, Z components
- Vector operations: addition, subtraction, multiplication, division
- Utility functions: Length, Normalize, Dot product, Cross product

#### **Transform3D.cs** - 3D Transformations
- `RotateX()`, `RotateY()`, `RotateZ()` - Rotation matrices
- `Scale()` - Uniform scaling
- `Translate()` - Position transformation

#### **Renderer2D.cs** - 2D Drawing Primitives
- `Clear()` - Fill framebuffer with color
- `DrawPixel()` - Draw individual pixels
- `DrawLine()` - Bresenham's line algorithm
- `DrawCharacter()` - 5x7 pixel font (A-Z, 0-9, special chars)
- `DrawText()` - String rendering with automatic spacing

#### **Mesh3D.cs** - 3D Geometry
- Stores vertices and edges for 3D shapes
- Factory methods for common shapes:
  - `CreateCube()` - Standard cube mesh
  - `CreatePyramid()` - Pyramid with square base
  - `CreateDiamond()` - Octahedron/diamond shape

#### **Renderer3D.cs** - 3D Rendering
- Perspective projection from 3D to 2D
- `DrawMesh()` - Renders 3D meshes with transformations
- Configurable FOV and view distance

#### **IScene.cs** - Scene Interface
```csharp
public interface IScene
{
    void Initialize();
    void Update(double deltaTime);
    void Render(Renderer2D renderer2D, Renderer3D renderer3D);
    void OnResize(int width, int height);
}
```

#### **Program.cs** - Main Application
- Direct3D 11 initialization and management
- Window creation and event handling
- Scene lifecycle management

## 🎨 Available Scenes

### SpinningCubesScene
- 5 colored cubes spinning at different speeds
- Cubes positioned in a cross pattern (center, left, right, top, bottom)
- Colors: White (center), Red (left), Green (right), Blue (top), Yellow (bottom)
- FPS counter display

### ShapesScene
- Demonstrates pyramids and diamonds
- 4 shapes on the corners (2 pyramids, 2 diamonds)
- Center shape alternates between pyramid and diamond every 2 seconds
- Different background color (dark purple)
- Scene name display

## 🔄 How to Swap Scenes

To change which scene is rendered, simply modify **Program.cs** in the `OnLoad()` method:

```csharp
private static void OnLoad()
{
    Console.WriteLine("Window loaded, initializing Direct3D...");
    InitializeD3D();
    
    // Initialize rendering components
    _renderer2D = new Renderer2D(_framebuffer, _width, _height);
    _renderer3D = new Renderer3D(_renderer2D, _width, _height);
    
    // Choose your scene here:
    // _currentScene = new SpinningCubesScene();  // Original scene
    _currentScene = new ShapesScene();            // Shapes scene
    
    _currentScene.Initialize();
    
    Console.WriteLine($"Scene initialized: {_currentScene.GetType().Name}");
}
```

## 🎯 Creating a New Scene

1. **Create a new class** that implements `IScene`:

```csharp
using System;

namespace SilkNet2DEngine;

public class MyCustomScene : IScene
{
    private float _time;
    private Mesh3D _myMesh = null!;

    public void Initialize()
    {
        _time = 0f;
        _myMesh = Mesh3D.CreateCube(2.0f);
    }

    public void Update(double deltaTime)
    {
        _time += (float)deltaTime;
    }

    public void Render(Renderer2D renderer2D, Renderer3D renderer3D)
    {
        // Clear background
        renderer2D.Clear(0xFF000000);
        
        // Draw your 3D objects
        renderer3D.DrawMesh(
            _myMesh,
            new Vec3(0, 0, 0),              // position
            new Vec3(_time, _time, 0),      // rotation
            1.0f,                            // scale
            0xFFFFFFFF                       // color (ARGB)
        );
        
        // Draw 2D overlays
        renderer2D.DrawText(10, 10, "MY SCENE", 0xFFFFFFFF);
    }

    public void OnResize(int width, int height)
    {
        // Handle resize if needed
    }
}
```

2. **Activate your scene** in `Program.cs`:

```csharp
_currentScene = new MyCustomScene();
_currentScene.Initialize();
```

## 🎨 Color Format

Colors are stored as `uint` in ARGB format (little-endian):
- **Format**: `0xAARRGGBB` in code → `0xAABBGGRR` in memory
- **Examples**:
  - White: `0xFFFFFFFF`
  - Red: `0xFF0000FF`
  - Green: `0xFF00FF00`
  - Blue: `0xFFFF0000`
  - Yellow: `0xFF00FFFF`
  - Cyan: `0xFFFFFF00`
  - Magenta: `0xFFFF00FF`

## 📁 Project Structure

```
C:\dev\3d-engine2\
├── Program.cs                  # Main application & D3D11 setup
├── IScene.cs                   # Scene interface
├── SpinningCubesScene.cs       # Default scene with 5 cubes
├── ShapesScene.cs              # Demo scene with pyramids & diamonds
├── Renderer2D.cs               # 2D drawing primitives
├── Renderer3D.cs               # 3D projection and rendering
├── Mesh3D.cs                   # 3D geometry definitions
├── Vec3.cs                     # 3D vector math
├── Transform3D.cs              # 3D transformations
├── SilkNet2DEngine.csproj      # Project file
└── README.md                   # This file
```

## 🚀 Building and Running

```bash
# Build the project
dotnet build

# Run the application
dotnet run
```

## 🎮 Benefits of This Architecture

1. **Separation of Concerns**: 2D drawing, 3D rendering, and scene logic are separate
2. **Easy Scene Swapping**: Change one line to load a different scene
3. **Reusable Components**: All primitives and meshes can be used in any scene
4. **Extensible**: Easy to add new shapes, rendering features, or scenes
5. **Clean Code**: Each class has a single, well-defined responsibility

## 🔧 Technical Details

- **Rendering**: CPU-side software rendering (no GPU shaders)
- **API**: Direct3D 11 used as framebuffer
- **Graphics Pipeline**: Pixel manipulation → UpdateSubresource → CopyResource → Present
- **Coordinate System**: Right-handed, Y-up
- **Projection**: Simple perspective projection with configurable FOV
- **Line Drawing**: Bresenham's algorithm
- **Text Rendering**: Custom 5x7 pixel bitmap font

## 💡 Example Scene Ideas

Here are some ideas for new scenes you could create:

- **Solar System**: Planets orbiting around a sun
- **3D Grid**: Animated grid with wave effects
- **Particle System**: Simple particle effects
- **Tunnel**: Flying through a tunnel of shapes
- **Starfield**: 3D starfield with parallax
- **Wireframe City**: Simple building wireframes
- **DNA Helix**: Double helix animation
- **Geometric Patterns**: Animated mathematical shapes

## 📝 Notes

- FPS is unlocked (no vsync) for maximum performance testing
- Window resizing is fully supported
- All rendering is thread-safe within a single render loop
- The engine uses `unsafe` C# code for Direct3D interop

## Requirements

- .NET 8.0 SDK or later
- Windows OS (uses Direct3D 11)
- Visual Studio 2022 or any .NET-compatible IDE (optional)

Enjoy creating your own 3D scenes! 🎨✨
