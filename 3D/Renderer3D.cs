using System;

namespace SilkNet2DEngine;

/// <summary>
/// 3D renderer for projecting and drawing 3D meshes
/// </summary>
public class Renderer3D
{
    private Renderer2D _renderer2D;
    private int _width;
    private int _height;
    private float _fov = 90f;
    private float _viewDistance = 5f;

    public float FieldOfView
    {
        get => _fov;
        set => _fov = value;
    }

    public float ViewDistance
    {
        get => _viewDistance;
        set => _viewDistance = value;
    }

    public Renderer3D(Renderer2D renderer2D, int width, int height)
    {
        _renderer2D = renderer2D;
        _width = width;
        _height = height;
    }

    public void UpdateDimensions(int width, int height)
    {
        _width = width;
        _height = height;
    }

    /// <summary>
    /// Projects a 3D point to 2D screen coordinates
    /// </summary>
    public (int x, int y) Project3DTo2D(Vec3 v)
    {
        // Simple perspective projection
        float factor = _viewDistance / (_viewDistance + v.Z);
        float scale = Math.Min(_width, _height) / 4f;
        
        int x = (int)(_width / 2 + v.X * scale * factor);
        int y = (int)(_height / 2 - v.Y * scale * factor);
        
        return (x, y);
    }

    /// <summary>
    /// Draws a 3D mesh with transformations
    /// </summary>
    public void DrawMesh(Mesh3D mesh, Vec3 position, Vec3 rotation, float scale, uint color)
    {
        // Transform all vertices
        Vec3[] transformedVertices = new Vec3[mesh.Vertices.Length];
        
        for (int i = 0; i < mesh.Vertices.Length; i++)
        {
            Vec3 v = mesh.Vertices[i];
            
            // Scale
            v = Transform3D.Scale(v, scale);
            
            // Apply rotations
            v = Transform3D.RotateX(v, rotation.X);
            v = Transform3D.RotateY(v, rotation.Y);
            v = Transform3D.RotateZ(v, rotation.Z);
            
            // Translate to position
            v = Transform3D.Translate(v, position);
            
            transformedVertices[i] = v;
        }
        
        // Draw all edges
        foreach (var (v0, v1) in mesh.Edges)
        {
            var (x0, y0) = Project3DTo2D(transformedVertices[v0]);
            var (x1, y1) = Project3DTo2D(transformedVertices[v1]);
            
            _renderer2D.DrawLine(x0, y0, x1, y1, color);
        }
    }

    /// <summary>
    /// Convenience method to draw a mesh at position with default rotation
    /// </summary>
    public void DrawMesh(Mesh3D mesh, Vec3 position, uint color)
    {
        DrawMesh(mesh, position, new Vec3(0, 0, 0), 1.0f, color);
    }
}
