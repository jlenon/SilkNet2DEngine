using System;

namespace SilkNet2DEngine;

/// <summary>
/// Represents a 3D mesh with vertices and edges
/// </summary>
public class Mesh3D
{
    public Vec3[] Vertices { get; set; }
    public (int, int)[] Edges { get; set; }

    public Mesh3D(Vec3[] vertices, (int, int)[] edges)
    {
        Vertices = vertices;
        Edges = edges;
    }

    /// <summary>
    /// Creates a cube mesh centered at origin with specified size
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

        (int, int)[] edges = new (int, int)[]
        {
            // Back face
            (0, 1), (1, 2), (2, 3), (3, 0),
            // Front face
            (4, 5), (5, 6), (6, 7), (7, 4),
            // Connecting edges
            (0, 4), (1, 5), (2, 6), (3, 7)
        };

        return new Mesh3D(vertices, edges);
    }

    /// <summary>
    /// Creates a pyramid mesh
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

        (int, int)[] edges = new (int, int)[]
        {
            // Base square
            (1, 2), (2, 3), (3, 4), (4, 1),
            // Edges to apex
            (0, 1), (0, 2), (0, 3), (0, 4)
        };

        return new Mesh3D(vertices, edges);
    }

    /// <summary>
    /// Creates a diamond/octahedron mesh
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

        (int, int)[] edges = new (int, int)[]
        {
            // Top pyramid
            (0, 1), (0, 2), (0, 3), (0, 4),
            // Middle ring
            (1, 2), (2, 3), (3, 4), (4, 1),
            // Bottom pyramid
            (5, 1), (5, 2), (5, 3), (5, 4)
        };

        return new Mesh3D(vertices, edges);
    }
}
