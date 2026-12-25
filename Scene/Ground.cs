using MyTrainJourney.Core;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// الأرض الخضراء والحشائش الثابتة (من غير تمايل) اللي بتجري مع القطار
public sealed class Ground : IDisposable
{
    private const float WrapHalfWidth = 3.2f;

    private readonly ShapeMesh _groundMesh;
    private readonly ShapeMesh _grassMesh;
    private readonly List<float> _grassXs = new();

    public Ground()
    {
        // مستطيل الأرض الخضراء اللي تحت السكة (متدرج من غامق لفاتح)
        float[] groundVertices =
        {
            -3.6f, -1.50f, 0.0f,  0.14f, 0.42f, 0.16f, 1.0f,
             3.6f, -1.50f, 0.0f,  0.14f, 0.42f, 0.16f, 1.0f,
            -3.6f, -0.35f, 0.0f,  0.28f, 0.68f, 0.28f, 1.0f,
             3.6f, -0.35f, 0.0f,  0.28f, 0.68f, 0.28f, 1.0f
        };
        _groundMesh = new ShapeMesh(groundVertices, PrimitiveType.TriangleStrip);

        // حشيشة واحدة (3 مثلثات رفيعة) ثابتة من غير تمايل
        float[] grassVertices =
        {
            -0.018f, 0f, 0f,  0.12f, 0.46f, 0.20f, 1f,
             0.018f, 0f, 0f,  0.12f, 0.46f, 0.20f, 1f,
             0.000f, 0.08f, 0f, 0.38f, 0.82f, 0.36f, 1f,

            -0.028f, 0f, 0f,  0.12f, 0.46f, 0.20f, 1f,
            -0.004f, 0f, 0f,  0.12f, 0.46f, 0.20f, 1f,
            -0.035f, 0.06f, 0f, 0.38f, 0.82f, 0.36f, 1f,

             0.004f, 0f, 0f,  0.12f, 0.46f, 0.20f, 1f,
             0.028f, 0f, 0f,  0.12f, 0.46f, 0.20f, 1f,
             0.035f, 0.06f, 0f, 0.38f, 0.82f, 0.36f, 1f,
        };
        _grassMesh = new ShapeMesh(grassVertices, PrimitiveType.Triangles);

        // نرص أماكن الحشائش من الشمال لليمين كل 0.45
        for (float x = -WrapHalfWidth; x <= WrapHalfWidth; x += 0.45f)
        {
            _grassXs.Add(x);
        }
    }

    public void Update(float move)
    {
        // الحشائش بتمشي شمال قريب من سرعة الفلنكات (0.95) وأول ما تخرج تلف ترجع يمين
        for (int i = 0; i < _grassXs.Count; i++)
        {
            _grassXs[i] -= move * 0.95f;
            if (_grassXs[i] < -WrapHalfWidth)
            {
                _grassXs[i] += WrapHalfWidth * 2f;
            }
        }
    }

    public void DrawBase(Shader shader, Vector4 tint)
    {
        // بترسم الأرض نفسها (قبل السكة والقطار)
        shader.SetVector4("uColorTint", tint);
        shader.SetMatrix4("uModel", Matrix4.Identity);
        _groundMesh.Draw();
    }

    public void DrawGrass(Shader shader, Vector4 tint)
    {
        // بترسم الحشائش قدام خالص (بعد القطار) في كل الأماكن اللي في القائمة
        shader.SetVector4("uColorTint", tint);
        foreach (float x in _grassXs)
        {
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(new Vector2(x, -0.62f)));
            _grassMesh.Draw();
        }
        shader.SetMatrix4("uModel", Matrix4.Identity);
    }

    public void Dispose()
    {
        _groundMesh.Dispose();
        _grassMesh.Dispose();
    }
}
