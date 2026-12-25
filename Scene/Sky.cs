using MyTrainJourney.Core;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// السماء (نهار/ليل) + الشمس من غير أشعة + القمر والنجوم + 4 سحب بيلفوا بنفس السرعة والحجم
public sealed class Sky : IDisposable
{
    private const float WrapHalfWidth = 2.6f;
    private const float CloudSpeed = 0.02f;

    private readonly ShapeMesh _daySkyMesh;
    private readonly ShapeMesh _nightSkyMesh;
    private readonly ShapeMesh _sunMesh;
    private readonly ShapeMesh _moonMesh;
    private readonly ShapeMesh _starsMesh;
    private readonly ShapeMesh _cloudCenterMesh;
    private readonly ShapeMesh _cloudSideMesh;

    private readonly List<Vector2> _cloudPositions = new();

    public bool IsNight { get; private set; }

    public Sky()
    {
        // 1. سماء النهار (متدرجة)
        float[] daySkyVertices =
        {
            -3.6f, -0.35f, 0.0f,  0.76f, 0.90f, 0.99f, 1.0f,
             3.6f, -0.35f, 0.0f,  0.82f, 0.92f, 0.98f, 1.0f,
            -3.6f,  2.00f, 0.0f,  0.22f, 0.58f, 0.92f, 1.0f,
             3.6f,  2.00f, 0.0f,  0.28f, 0.64f, 0.95f, 1.0f
        };
        _daySkyMesh = new ShapeMesh(daySkyVertices, PrimitiveType.TriangleStrip);

        // 2. سماء الليل (متدرجة)
        float[] nightSkyVertices =
        {
            -3.6f, -0.35f, 0.0f,  0.08f, 0.12f, 0.26f, 1.0f,
             3.6f, -0.35f, 0.0f,  0.10f, 0.14f, 0.28f, 1.0f,
            -3.6f,  2.00f, 0.0f,  0.02f, 0.03f, 0.10f, 1.0f,
             3.6f,  2.00f, 0.0f,  0.03f, 0.04f, 0.12f, 1.0f
        };
        _nightSkyMesh = new ShapeMesh(nightSkyVertices, PrimitiveType.TriangleStrip);

        // 3. الشمس (بدون أشعة)
        _sunMesh = Shapes.CreateCircle(
            Vector2.Zero, 0.14f,
            new Vector4(1.00f, 0.98f, 0.78f, 1.0f),
            new Vector4(1.00f, 0.78f, 0.22f, 1.0f),
            segments: 36, filled: true);

        // 4. القمر
        _moonMesh = Shapes.CreateCircle(
            Vector2.Zero, 0.14f,
            new Vector4(0.98f, 0.98f, 0.92f, 1.0f),
            new Vector4(0.80f, 0.84f, 0.94f, 1.0f),
            segments: 36, filled: true);

        // 5. النجوم (كلهم في VAO/VBO واحد بنوع Points عشان يترسموا مرة واحدة)
        // الرقم 42 ثابت عشان النجوم تطلع في نفس أماكنها كل مرة نفتح البرنامج
        var rng = new Random(42);
        var starData = new List<float>();
        for (int i = 0; i < 65; i++)
        {
            float sx = -2.2f + (float)rng.NextDouble() * 4.4f;
            float sy = -0.10f + (float)rng.NextDouble() * 1.05f;
            float b = 0.72f + (float)rng.NextDouble() * 0.28f;
            starData.Add(sx); starData.Add(sy); starData.Add(0f);
            starData.Add(b);  starData.Add(b);  starData.Add(1f); starData.Add(1f);
        }
        _starsMesh = new ShapeMesh(starData.ToArray(), PrimitiveType.Points);

        // 6. السُحب (3 دوائر بيضاوية مدمجة)
        _cloudCenterMesh = Shapes.CreateEllipse(
            Vector2.Zero, 0.15f, 0.068f,
            Vector4.One, new Vector4(0.88f, 0.93f, 0.98f, 0.95f), 28, filled: true);
        _cloudSideMesh = Shapes.CreateEllipse(
            Vector2.Zero, 0.10f, 0.050f,
            Vector4.One, new Vector4(0.86f, 0.92f, 0.98f, 0.92f), 24, filled: true);

        _cloudPositions.Add(new Vector2(-1.95f, 0.62f));
        _cloudPositions.Add(new Vector2(-0.65f, 0.74f));
        _cloudPositions.Add(new Vector2( 0.65f, 0.56f));
        _cloudPositions.Add(new Vector2( 1.95f, 0.68f));
    }

    public void ToggleNight() => IsNight = !IsNight;

    public void Update(float dt, float trainSpeed)
    {
        // السحب بتتحرك لوحدها شوية + حتة صغيرة من سرعة القطار، ولما تخرج شمال ترجع يمين
        for (int i = 0; i < _cloudPositions.Count; i++)
        {
            Vector2 pos = _cloudPositions[i];
            pos.X -= (CloudSpeed + trainSpeed * 0.04f) * dt;
            if (pos.X < -WrapHalfWidth)
            {
                pos.X += WrapHalfWidth * 2f;
            }
            _cloudPositions[i] = pos;
        }
    }

    public void Draw(Shader shader)
    {
        Vector2 celestialPos = new Vector2(1.15f, 0.65f);
        shader.SetVector4("uColorTint", Vector4.One);
        shader.SetMatrix4("uModel", Matrix4.Identity);

        // بالليل نرسم سماء الليل + النجوم + القمر، وفي النهار سماء النهار + الشمس
        if (IsNight)
        {
            _nightSkyMesh.Draw();
            _starsMesh.Draw();
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(celestialPos));
            _moonMesh.Draw();
        }
        else
        {
            _daySkyMesh.Draw();
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(celestialPos));
            _sunMesh.Draw();
        }

        // السُحب (كلهم بنفس الحجم)
        Vector4 cloudTint = IsNight ? new Vector4(0.32f, 0.36f, 0.50f, 0.85f) : Vector4.One;
        shader.SetVector4("uColorTint", cloudTint);
        foreach (Vector2 pos in _cloudPositions)
        {
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(pos));
            _cloudCenterMesh.Draw();
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(pos + new Vector2(-0.11f, -0.015f)));
            _cloudSideMesh.Draw();
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(pos + new Vector2( 0.11f, -0.015f)));
            _cloudSideMesh.Draw();
        }

        shader.SetMatrix4("uModel", Matrix4.Identity);
    }

    public void Dispose()
    {
        _daySkyMesh.Dispose();
        _nightSkyMesh.Dispose();
        _sunMesh.Dispose();
        _moonMesh.Dispose();
        _starsMesh.Dispose();
        _cloudCenterMesh.Dispose();
        _cloudSideMesh.Dispose();
    }
}
