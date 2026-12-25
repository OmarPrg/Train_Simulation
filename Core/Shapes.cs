using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Core;

/// <summary>
/// Wraps an OpenGL VAO + VBO pair for a 2D shape with per-vertex RGBA colors.
/// Vertex layout: [X, Y, Z, R, G, B, A] (7 floats per vertex).
/// </summary>
public sealed class ShapeMesh : IDisposable
{
    public const int FloatsPerVertex = 7;

    public int Vao { get; }
    public int Vbo { get; }
    public int VertexCount { get; }
    public PrimitiveType Primitive { get; }

    private bool _disposed;

    public ShapeMesh(float[] vertexData, PrimitiveType primitive)
    {
        Primitive = primitive;
        VertexCount = vertexData.Length / FloatsPerVertex;

        Vao = GL.GenVertexArray();
        GL.BindVertexArray(Vao);

        Vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, Vbo);
        GL.BufferData(
            BufferTarget.ArrayBuffer,
            vertexData.Length * sizeof(float),
            vertexData,
            BufferUsageHint.StaticDraw);

        int stride = FloatsPerVertex * sizeof(float);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
        GL.EnableVertexAttribArray(0);

        GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));
        GL.EnableVertexAttribArray(1);

        GL.BindVertexArray(0);
    }

    public void Draw()
    {
        GL.BindVertexArray(Vao);
        GL.DrawArrays(Primitive, 0, VertexCount);
        GL.BindVertexArray(0);
    }

    public void Dispose()
    {
        if (_disposed) return;
        GL.DeleteBuffer(Vbo);
        GL.DeleteVertexArray(Vao);
        _disposed = true;
    }
}

/// <summary>
/// Reusable 2D geometric shape builders and model matrix helper.
/// </summary>
public static class Shapes
{
    public static ShapeMesh CreateCircle(
        Vector2 center,
        float radius,
        Vector4 centerColor,
        Vector4 edgeColor,
        int segments = 36,
        bool filled = true)
        => CreateEllipse(center, radius, radius, centerColor, edgeColor, segments, filled);

    public static ShapeMesh CreateEllipse(
        Vector2 center,
        float radiusX,
        float radiusY,
        Vector4 centerColor,
        Vector4 edgeColor,
        int segments = 36,
        bool filled = true)
    {
        var data = new List<float>((segments + 2) * ShapeMesh.FloatsPerVertex);

        if (filled)
        {
            AddVertex(data, center, centerColor);
            for (int i = 0; i <= segments; i++)
            {
                float angle = MathF.Tau * i / segments;
                var point = new Vector2(
                    center.X + radiusX * MathF.Cos(angle),
                    center.Y + radiusY * MathF.Sin(angle));
                AddVertex(data, point, edgeColor);
            }
            return new ShapeMesh(data.ToArray(), PrimitiveType.TriangleFan);
        }

        for (int i = 0; i < segments; i++)
        {
            float angle = MathF.Tau * i / segments;
            var point = new Vector2(
                center.X + radiusX * MathF.Cos(angle),
                center.Y + radiusY * MathF.Sin(angle));
            AddVertex(data, point, edgeColor);
        }
        return new ShapeMesh(data.ToArray(), PrimitiveType.LineLoop);
    }

    public static Matrix4 CreateModelMatrix2D(
        Vector2 position,
        float rotationRadians = 0f,
        Vector2? scale = null,
        float shearX = 0f)
    {
        Vector2 s = scale ?? Vector2.One;
        Matrix4 scaleMat = Matrix4.CreateScale(s.X, s.Y, 1f);

        Matrix4 shearMat = Matrix4.Identity;
        shearMat.M21 = shearX;

        Matrix4 rotMat = Matrix4.CreateRotationZ(rotationRadians);
        Matrix4 transMat = Matrix4.CreateTranslation(position.X, position.Y, 0f);

        return scaleMat * shearMat * rotMat * transMat;
    }

    private static void AddVertex(List<float> buffer, Vector2 pos, Vector4 color)
    {
        buffer.Add(pos.X);
        buffer.Add(pos.Y);
        buffer.Add(0f);
        buffer.Add(color.X);
        buffer.Add(color.Y);
        buffer.Add(color.Z);
        buffer.Add(color.W);
    }
}
