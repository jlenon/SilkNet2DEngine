# AGENTS.md - Development Guide for Silk.NET 3D Engine

Guide for AI coding agents working in this repository.

## 🔨 Build & Run Commands

```bash
# Build
dotnet build

# Run
dotnet run

# No unit tests - visual application requires manual testing
```

## 📁 Project Structure

```
├── Program.cs              # Entry point & D3D11 setup
├── 2D/Renderer2D.cs        # 2D drawing (pixels, lines, text)
├── 3D/                     # Vec3, Transform3D, Mesh3D, Renderer3D
└── Scences/                # IScene interface & scene implementations
```

## 🎨 Code Style

### Imports & Namespace
```csharp
using System;
using Silk.NET.Windowing;  // Third-party after System

namespace SilkNet2DEngine;  // File-scoped namespace
```

### Naming Conventions
- **Classes/Interfaces**: PascalCase (`Renderer2D`, `IScene`)
- **Methods/Properties**: PascalCase (`DrawPixel`, `FieldOfView`)
- **Private fields**: `_camelCase` with underscore (`_framebuffer`, `_width`)
- **Public fields**: PascalCase (`X`, `Y`, `Z` in Vec3)
- **Parameters/locals**: camelCase (`deltaTime`, `color`)

### Formatting
- **Indentation**: 4 spaces
- **Braces**: Same line (K&R style)
- **Types**: Explicit over `var` for clarity
- **Spacing**: Space after keywords (`if (condition)`)

### Types & Nullability
```csharp
// Nullable enabled in .csproj
IWindow? _window;                    // Nullable reference
Mesh3D _mesh = null!;                // Late initialization
public unsafe class Renderer2D { }   // Unsafe for pointers
ID3D11Device* _device;               // Pointer for D3D11
```

### Comments
```csharp
/// <summary>
/// XML docs for public APIs
/// </summary>
public void DrawLine(...) 
{
    // Inline comments for implementation details
}
```

### Error Handling
```csharp
// Check D3D HRESULTs
if (result < 0)
{
    throw new Exception($"Failed: {result:X}");
}

// Bounds checking in hot paths
if (x >= 0 && x < _width && y >= 0 && y < _height)
{
    _framebuffer[y * _width + x] = color;
}

// No exceptions in render loop
```

## 🏗️ Architecture Patterns

### Scene Interface
```csharp
public interface IScene
{
    void Initialize();
    void Update(double deltaTime);
    void Render(Renderer2D r2d, Renderer3D r3d);
    void OnResize(int width, int height);
}
```

### Factory Methods
```csharp
public static Mesh3D CreateCube(float size = 1.0f)
```

### Resource Management
- D3D11 pointers: Manual `->Release()` in `OnClosing()`
- Managed objects: Garbage collected
- No allocations in render loop

## 🎮 Color Format

ARGB `uint` (little-endian: `0xAARRGGBB` → memory `0xAABBGGRR`):
```csharp
0xFFFFFFFF  // White
0xFF0000FF  // Red
0xFF00FF00  // Green
0xFFFF0000  // Blue
0xFF00FFFF  // Yellow
```

## 🚀 Adding Features

### New Scene
1. Create in `Scences/` implementing `IScene`
2. Initialize resources in `Initialize()`
3. Update state in `Update(deltaTime)`
4. Draw in `Render(r2d, r3d)`
5. Activate: `_currentScene = new MyScene();` in `Program.OnLoad()`

### New 3D Shape
Add factory to `Mesh3D.cs`:
```csharp
public static Mesh3D CreateMyShape(float size = 1.0f)
{
    Vec3[] vertices = new Vec3[] { /* ... */ };
    (int, int)[] edges = new (int, int)[] { /* ... */ };
    return new Mesh3D(vertices, edges);
}
```

### New 2D Primitive
Add to `Renderer2D.cs`:
```csharp
public void DrawMyPrimitive(int x, int y, uint color)
{
    // Use DrawPixel() as building block
    // Handle bounds checking
}
```

## ⚠️ Important Notes

1. **Unsafe code**: Pointers for D3D11 interop, mark with `unsafe`
2. **VTable calls**: Use `->` operator for interface methods
3. **No shaders**: CPU-side rendering only
4. **Folder naming**: `Scences/` has typo - maintain consistency
5. **Scene swap**: Change one line in `Program.OnLoad()`
6. **Performance**: Avoid allocations in `OnRender()` loop
7. **Swap chain**: Must use `SwapEffect.FlipDiscard` with `BufferCount = 2`

## 📋 Pre-Commit Checklist

- [ ] `dotnet build` succeeds with 0 warnings
- [ ] Naming follows conventions (`_privateField`, `PublicMethod`)
- [ ] Nullable annotations correct (`Type?` or `= null!`)
- [ ] XML docs on public APIs (`/// <summary>`)
- [ ] Unsafe blocks marked appropriately
- [ ] No allocations in render loop
- [ ] Resources released in `OnClosing()`
- [ ] Manual testing done (run app, verify visuals)

## 🔍 Common Issues

- **Black screen**: Verify `SwapEffect.FlipDiscard` + persistent `_backBufferTexture`
- **Build errors**: Check `AllowUnsafeBlocks` true in .csproj
- **Null reference**: Use `= null!` for late-initialized fields
- **Wrong colors**: ARGB is little-endian (`0xAABBGGRR` in memory)
- **Flickering**: Keep back buffer reference, don't get/release each frame

## 📖 Reference

- **Target**: .NET 8.0, Windows (D3D11)
- **Packages**: Silk.NET 2.21.0 (Windowing, Direct3D11, DXGI, Core)
- **Unsafe**: Enabled in project
- **Nullable**: Enabled
- **Rendering**: Software renderer, no GPU shaders
- **Coordinate system**: Right-handed, Y-up
