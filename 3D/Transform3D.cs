using System;

namespace SilkNet2DEngine;

/// <summary>
/// 3D transformation utilities for rotation, scaling, and translation
/// </summary>
public static class Transform3D
{
    public static Vec3 RotateX(Vec3 v, float angle)
    {
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);
        return new Vec3(
            v.X,
            v.Y * cos - v.Z * sin,
            v.Y * sin + v.Z * cos
        );
    }

    public static Vec3 RotateY(Vec3 v, float angle)
    {
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);
        return new Vec3(
            v.X * cos + v.Z * sin,
            v.Y,
            -v.X * sin + v.Z * cos
        );
    }

    public static Vec3 RotateZ(Vec3 v, float angle)
    {
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);
        return new Vec3(
            v.X * cos - v.Y * sin,
            v.X * sin + v.Y * cos,
            v.Z
        );
    }

    public static Vec3 Scale(Vec3 v, float scale)
    {
        return new Vec3(v.X * scale, v.Y * scale, v.Z * scale);
    }

    public static Vec3 Translate(Vec3 v, Vec3 offset)
    {
        return v + offset;
    }
}
