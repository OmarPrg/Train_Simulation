using MyTrainJourney.Core;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// السكة الحديد: الحصى + الفلنكات اللي بتلف + القضيبين الحديد فوقهم
public sealed class Track : IDisposable
{
    public const float RailY = -0.35f;
    private const float WrapHalfWidth = 3.2f;

    private readonly ShapeMesh _trackBedMesh;
    private readonly ShapeMesh _sleeperMesh;
    private readonly ShapeMesh _railsMesh;
    private readonly List<float> _sleeperXs = new();

    public Track()
    {
        // قاعدة الحصى الرمادي تحت الفلنكات
        float[] trackBedVertices =
        {
            -3.6f, RailY - 0.055f, 0.0f,  0.30f, 0.28f, 0.26f, 1.0f,
             3.6f, RailY - 0.055f, 0.0f,  0.30f, 0.28f, 0.26f, 1.0f,
            -3.6f, RailY + 0.004f, 0.0f,  0.48f, 0.46f, 0.44f, 1.0f,
             3.6f, RailY + 0.004f, 0.0f,  0.48f, 0.46f, 0.44f, 1.0f
        };
        _trackBedMesh = new ShapeMesh(trackBedVertices, PrimitiveType.TriangleStrip);

        // فلنكة خشب واحدة بنكررها بالـ uModel بدل ما نكتبها 45 مرة
        float[] sleeperVertices =
        {
            -0.018f, RailY - 0.032f, 0.0f,  0.36f, 0.22f, 0.10f, 1.0f,
             0.018f, RailY - 0.032f, 0.0f,  0.36f, 0.22f, 0.10f, 1.0f,
            -0.018f, RailY + 0.005f, 0.0f,  0.52f, 0.34f, 0.18f, 1.0f,
             0.018f, RailY + 0.005f, 0.0f,  0.52f, 0.34f, 0.18f, 1.0f
        };
        _sleeperMesh = new ShapeMesh(sleeperVertices, PrimitiveType.TriangleStrip);

        // نوزع الفلنكات من الشمال لليمين كل 0.14
        for (float x = -WrapHalfWidth; x <= WrapHalfWidth; x += 0.14f)
        {
            _sleeperXs.Add(x);
        }

        // القضيبين الحديد (خطين أفقيين بيترسموا فوق الفلنكات)
        float[] railVertices =
        {
            -3.6f, RailY + 0.006f, 0.0f,  0.84f, 0.88f, 0.94f, 1.0f,
             3.6f, RailY + 0.006f, 0.0f,  0.84f, 0.88f, 0.94f, 1.0f,
            -3.6f, RailY - 0.004f, 0.0f,  0.52f, 0.56f, 0.62f, 1.0f,
             3.6f, RailY - 0.004f, 0.0f,  0.52f, 0.56f, 0.62f, 1.0f
        };
        _railsMesh = new ShapeMesh(railVertices, PrimitiveType.Lines);
    }

    public void Update(float move)
    {
        // نحرك الفلنكات شمال بسرعة القطار، واللي تخرج شمال تلف ترجع يمين
        for (int i = 0; i < _sleeperXs.Count; i++)
        {
            _sleeperXs[i] -= move;
            if (_sleeperXs[i] < -WrapHalfWidth)
            {
                _sleeperXs[i] += WrapHalfWidth * 2f;
            }
        }
    }

    public void Draw(Shader shader, Vector4 tint)
    {
        // الترتيب مهم: الحصى الأول -> بعدين الفلنكات -> بعدين القضيبين فوقهم
        shader.SetVector4("uColorTint", tint);
        shader.SetMatrix4("uModel", Matrix4.Identity);
        _trackBedMesh.Draw();

        foreach (float x in _sleeperXs)
        {
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(new Vector2(x, 0f)));
            _sleeperMesh.Draw();
        }

        shader.SetMatrix4("uModel", Matrix4.Identity);
        _railsMesh.Draw();
    }

    public void Dispose()
    {
        _trackBedMesh.Dispose();
        _sleeperMesh.Dispose();
        _railsMesh.Dispose();
    }
}
