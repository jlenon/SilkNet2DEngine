using System;

namespace SilkNet2DEngine;

/// <summary>
/// Represents a 3D mesh with vertices and triangles
/// </summary>
public class Mesh3D
{
    public Vec3[] Vertices { get; set; }
    public (int, int, int)[] Triangles { get; set; }
    public bool EnableBackfaceCulling { get; set; }

    public Mesh3D(Vec3[] vertices, (int, int, int)[] triangles, bool enableBackfaceCulling = true)
    {
        Vertices = vertices;
        Triangles = triangles;
        EnableBackfaceCulling = enableBackfaceCulling;
    }

    /// <summary>
    /// Creates a cube mesh centered at origin with specified size (12 triangles - 2 per face)
    /// </summary>
    public static Mesh3D CreateCube(float size = 1.0f)
    {
        float half = size / 2;
        
        Vec3[] vertices = new Vec3[]
        {
            new Vec3(-half, -half, -half), // 0: back-bottom-left
            new Vec3( half, -half, -half), // 1: back-bottom-right
            new Vec3( half,  half, -half), // 2: back-top-right
            new Vec3(-half,  half, -half), // 3: back-top-left
            new Vec3(-half, -half,  half), // 4: front-bottom-left
            new Vec3( half, -half,  half), // 5: front-bottom-right
            new Vec3( half,  half,  half), // 6: front-top-right
            new Vec3(-half,  half,  half)  // 7: front-top-left
        };

        (int, int, int)[] triangles = new (int, int, int)[]
        {
            // Back face (z = -half)
            (0, 1, 2), (0, 2, 3),
            // Front face (z = +half)
            (4, 6, 5), (4, 7, 6),
            // Left face (x = -half)
            (0, 3, 7), (0, 7, 4),
            // Right face (x = +half)
            (1, 5, 6), (1, 6, 2),
            // Bottom face (y = -half)
            (0, 4, 5), (0, 5, 1),
            // Top face (y = +half)
            (3, 2, 6), (3, 6, 7)
        };

        return new Mesh3D(vertices, triangles);
    }

    /// <summary>
    /// Creates a pyramid mesh (5 vertices, 6 triangles - 4 sides + 2 base)
    /// </summary>
    public static Mesh3D CreatePyramid(float size = 1.0f)
    {
        float half = size / 2;
        
        Vec3[] vertices = new Vec3[]
        {
            new Vec3(0, half, 0),          // 0: apex
            new Vec3(-half, -half, -half), // 1: base corner
            new Vec3( half, -half, -half), // 2: base corner
            new Vec3( half, -half,  half), // 3: base corner
            new Vec3(-half, -half,  half)  // 4: base corner
        };

        (int, int, int)[] triangles = new (int, int, int)[]
        {
            // Base (2 triangles)
            (1, 2, 3), (1, 3, 4),
            // Side faces (4 triangles)
            (0, 2, 1), // back face
            (0, 3, 2), // right face
            (0, 4, 3), // front face
            (0, 1, 4)  // left face
        };

        return new Mesh3D(vertices, triangles);
    }

    /// <summary>
    /// Creates a diamond/octahedron mesh (6 vertices, 8 triangles)
    /// </summary>
    public static Mesh3D CreateDiamond(float size = 1.0f)
    {
        float half = size / 2;
        
        Vec3[] vertices = new Vec3[]
        {
            new Vec3(0, half, 0),          // 0: top apex
            new Vec3(-half, 0, 0),         // 1: left
            new Vec3(0, 0, -half),         // 2: back
            new Vec3(half, 0, 0),          // 3: right
            new Vec3(0, 0, half),          // 4: front
            new Vec3(0, -half, 0)          // 5: bottom apex
        };

        (int, int, int)[] triangles = new (int, int, int)[]
        {
            // Top pyramid (4 triangles)
            (0, 2, 1), // top-back-left
            (0, 3, 2), // top-back-right
            (0, 4, 3), // top-front-right
            (0, 1, 4), // top-front-left
            // Bottom pyramid (4 triangles)
            (5, 1, 2), // bottom-back-left
            (5, 2, 3), // bottom-back-right
            (5, 3, 4), // bottom-front-right
            (5, 4, 1)  // bottom-front-left
        };

        return new Mesh3D(vertices, triangles);
    }
}
