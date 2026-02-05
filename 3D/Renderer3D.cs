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
    /// Draws a triangle given three 2D screen coordinates
    /// </summary>
    private void DrawTriangle(int x0, int y0, int x1, int y1, int x2, int y2, uint color)
    {
        // Draw three edges of the triangle
        _renderer2D.DrawLine(x0, y0, x1, y1, color);
        _renderer2D.DrawLine(x1, y1, x2, y2, color);
        _renderer2D.DrawLine(x2, y2, x0, y0, color);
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
        
        int culledCount = 0;
        int drawnCount = 0;
        
        // Draw all triangles
        foreach (var (v0, v1, v2) in mesh.Triangles)
        {
            // Backface culling check
            if (mesh.EnableBackfaceCulling)
            {
                // Get the three vertices of the triangle
                Vec3 vert0 = transformedVertices[v0];
                Vec3 vert1 = transformedVertices[v1];
                Vec3 vert2 = transformedVertices[v2];
                
                // Calculate edge vectors
                Vec3 edge1 = new Vec3(vert1.X - vert0.X, vert1.Y - vert0.Y, vert1.Z - vert0.Z);
                Vec3 edge2 = new Vec3(vert2.X - vert0.X, vert2.Y - vert0.Y, vert2.Z - vert0.Z);
                
                // Calculate normal using cross product (edge1 × edge2)
                float normalX = edge1.Y * edge2.Z - edge1.Z * edge2.Y;
                float normalY = edge1.Z * edge2.X - edge1.X * edge2.Z;
                float normalZ = edge1.X * edge2.Y - edge1.Y * edge2.X;
                
                // Calculate triangle center
                float centerX = (vert0.X + vert1.X + vert2.X) / 3.0f;
                float centerY = (vert0.Y + vert1.Y + vert2.Y) / 3.0f;
                float centerZ = (vert0.Z + vert1.Z + vert2.Z) / 3.0f;
                
                // View vector: from triangle center to camera (camera is at 0,0,-viewDistance looking down +Z)
                float viewX = 0 - centerX;
                float viewY = 0 - centerY;
                float viewZ = -_viewDistance - centerZ;
                
                // Dot product of normal and view vector
                float dot = normalX * viewX + normalY * viewY + normalZ * viewZ;
                
                // Skip back-facing triangles (those facing away from camera)
                // Due to our triangle winding order, positive dot means back face
                if (dot > 0)
                {
                    culledCount++;
                    continue;
                }
            }
            
            var (x0, y0) = Project3DTo2D(transformedVertices[v0]);
            var (x1, y1) = Project3DTo2D(transformedVertices[v1]);
            var (x2, y2) = Project3DTo2D(transformedVertices[v2]);
            
            DrawTriangle(x0, y0, x1, y1, x2, y2, color);
            drawnCount++;
        }
        
        // Debug output (only occasionally to avoid spam)
        // Uncomment below to see culling statistics for center cube
        //if (mesh.EnableBackfaceCulling && position.X == 0 && position.Y == 0 && position.Z == 0)
        //{
        //    Console.WriteLine($"Center cube - Drawn: {drawnCount}/{mesh.Triangles.Length}, Culled: {culledCount}");
        //}
    }

    /// <summary>
    /// Convenience method to draw a mesh at position with default rotation
    /// </summary>
    public void DrawMesh(Mesh3D mesh, Vec3 position, uint color)
    {
        DrawMesh(mesh, position, new Vec3(0, 0, 0), 1.0f, color);
    }
}
