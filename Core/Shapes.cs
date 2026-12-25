using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Core;

// الصندوق اللي بيشيل VAO و VBO بتوع أي شكل عشان ما نكررش كود OpenGL كل مرة
// كل نقطة متخزنة 7 floats: [X, Y, Z, R, G, B, A]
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

        // بنعمل VAO و VBO على كارت الشاشة وننقل له أرقام النقط مرة واحدة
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

        // بنقول لكارت الشاشة: المكان أول 3 أرقام من أول السطر، واللون 4 أرقام بعدهم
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

// دوال مساعدة للدواير والبيضويات ومصفوفة التحريك/الدوران/التكبير
public static class Shapes
{
    // دالة مساعدة لرسم خط مستقيم (بلون واحد أو متدرج)
    public static ShapeMesh CreateLine(Vector2 start, Vector2 end, Vector4 color)
        => CreateLine(start, end, color, color);

    public static ShapeMesh CreateLine(Vector2 start, Vector2 end, Vector4 startColor, Vector4 endColor)
    {
        var data = new List<float>(2 * ShapeMesh.FloatsPerVertex);
        AddVertex(data, start, startColor);
        AddVertex(data, end, endColor);
        return new ShapeMesh(data.ToArray(), PrimitiveType.Lines);
    }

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
        // بنبني نقط الحافة بالـ cos و sin ونوصلهم بـ TriangleFan لو مليانة أو LineLoop لو إطار بس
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

        // الترتيب ده مهم: نكبر ونميل ونلف الأول عند الصفر، وبعدين ننقل لمكانه
        return scaleMat * shearMat * rotMat * transMat;
    }

    private static void AddVertex(List<float> buffer, Vector2 pos, Vector4 color)
    {
        // بتحط الـ 7 أرقام بتوع النقطة الواحدة بالترتيب (X, Y, Z=0, R, G, B, A)
        buffer.Add(pos.X);
        buffer.Add(pos.Y);
        buffer.Add(0f);
        buffer.Add(color.X);
        buffer.Add(color.Y);
        buffer.Add(color.Z);
        buffer.Add(color.W);
    }
}
