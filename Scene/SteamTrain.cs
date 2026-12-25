using MyTrainJourney.Core;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// القاطرة كلها + تكرار العربة من Carriage.cs + العجل الـ 6 اللي بيلفوا مع السرعة
public sealed class SteamTrain : IDisposable
{
    public const float RailY = Track.RailY;
    private const float WheelRadius = 0.044f;

    // أماكن مراكز العربيات ورا القاطرة (عربة واحدة بتتكرر!)
    private static readonly float[] CarriageXs = { -0.43f, -0.09f };
    private static readonly float[] WheelXs = { -0.51f, -0.35f, -0.17f, -0.01f, 0.17f, 0.35f };

    // القاطرة
    private readonly ShapeMesh _redBodyMesh;
    private readonly ShapeMesh _frontBoilerMesh;
    private readonly ShapeMesh _capsMesh;
    private readonly ShapeMesh _brassLineMesh;
    private readonly ShapeMesh _domeMesh;
    private readonly ShapeMesh _headlightNoseMesh;
    private readonly ShapeMesh _headlightBeamMesh;
    private readonly ShapeMesh _cabDayWindowMesh;
    private readonly ShapeMesh _cabNightWindowMesh;

    // العربة القابلة للتكرار (ملف منفصل: Carriage.cs)
    private readonly Carriage _carriage;

    // العجلة الدوّارة (دايرة + إطار خارجي + خطين متقاطعين)
    private readonly ShapeMesh _wheelFillMesh;
    private readonly ShapeMesh _wheelRimMesh;
    private readonly ShapeMesh _wheelSpokesMesh;
    private float _wheelAngle;

    public SteamTrain()
    {
        // 1. الكابينة الحمراء + الشاسيه الأحمر + المصد المثلث
        float[] redBodyVertices =
        {
            0.11f, RailY + 0.044f, 0f,  0.72f, 0.14f, 0.14f, 1f,
            0.23f, RailY + 0.044f, 0f,  0.72f, 0.14f, 0.14f, 1f,
            0.23f, RailY + 0.215f, 0f,  0.94f, 0.26f, 0.22f, 1f,

            0.11f, RailY + 0.044f, 0f,  0.72f, 0.14f, 0.14f, 1f,
            0.23f, RailY + 0.215f, 0f,  0.94f, 0.26f, 0.22f, 1f,
            0.11f, RailY + 0.215f, 0f,  0.94f, 0.26f, 0.22f, 1f,

            0.11f, RailY + 0.038f, 0f,  0.82f, 0.18f, 0.15f, 1f,
            0.43f, RailY + 0.038f, 0f,  0.82f, 0.18f, 0.15f, 1f,
            0.43f, RailY + 0.054f, 0f,  0.95f, 0.30f, 0.22f, 1f,

            0.11f, RailY + 0.038f, 0f,  0.82f, 0.18f, 0.15f, 1f,
            0.43f, RailY + 0.054f, 0f,  0.95f, 0.30f, 0.22f, 1f,
            0.11f, RailY + 0.054f, 0f,  0.95f, 0.30f, 0.22f, 1f,

            0.410f, RailY + 0.038f, 0f,  0.78f, 0.15f, 0.12f, 1f,
            0.485f, RailY + 0.020f, 0f,  0.96f, 0.32f, 0.20f, 1f,
            0.410f, RailY + 0.095f, 0f,  0.90f, 0.22f, 0.16f, 1f,
        };
        _redBodyMesh = new ShapeMesh(redBodyVertices, PrimitiveType.Triangles);

        // 2. المرجل الأسود + المدخنة
        float[] frontBoilerVertices =
        {
            0.23f, RailY + 0.052f, 0f,  0.16f, 0.18f, 0.22f, 1f,
            0.41f, RailY + 0.052f, 0f,  0.16f, 0.18f, 0.22f, 1f,
            0.41f, RailY + 0.165f, 0f,  0.30f, 0.34f, 0.40f, 1f,

            0.23f, RailY + 0.052f, 0f,  0.16f, 0.18f, 0.22f, 1f,
            0.41f, RailY + 0.165f, 0f,  0.30f, 0.34f, 0.40f, 1f,
            0.23f, RailY + 0.165f, 0f,  0.30f, 0.34f, 0.40f, 1f,

            0.345f, RailY + 0.165f, 0f,  0.15f, 0.17f, 0.20f, 1f,
            0.385f, RailY + 0.165f, 0f,  0.15f, 0.17f, 0.20f, 1f,
            0.385f, RailY + 0.255f, 0f,  0.28f, 0.31f, 0.36f, 1f,

            0.345f, RailY + 0.165f, 0f,  0.15f, 0.17f, 0.20f, 1f,
            0.385f, RailY + 0.255f, 0f,  0.28f, 0.31f, 0.36f, 1f,
            0.345f, RailY + 0.255f, 0f,  0.28f, 0.31f, 0.36f, 1f,
        };
        _frontBoilerMesh = new ShapeMesh(frontBoilerVertices, PrimitiveType.Triangles);

        // 3. كاب الكابينة الرمادي + كاب المدخنة الذهبي
        float[] capsVertices =
        {
            0.095f, RailY + 0.215f, 0f,  0.18f, 0.20f, 0.24f, 1f,
            0.245f, RailY + 0.215f, 0f,  0.18f, 0.20f, 0.24f, 1f,
            0.245f, RailY + 0.236f, 0f,  0.32f, 0.35f, 0.42f, 1f,

            0.095f, RailY + 0.215f, 0f,  0.18f, 0.20f, 0.24f, 1f,
            0.245f, RailY + 0.236f, 0f,  0.32f, 0.35f, 0.42f, 1f,
            0.095f, RailY + 0.236f, 0f,  0.32f, 0.35f, 0.42f, 1f,

            0.335f, RailY + 0.255f, 0f,  0.85f, 0.65f, 0.18f, 1f,
            0.395f, RailY + 0.255f, 0f,  0.85f, 0.65f, 0.18f, 1f,
            0.395f, RailY + 0.275f, 0f,  0.98f, 0.82f, 0.30f, 1f,

            0.335f, RailY + 0.255f, 0f,  0.85f, 0.65f, 0.18f, 1f,
            0.395f, RailY + 0.275f, 0f,  0.98f, 0.82f, 0.30f, 1f,
            0.335f, RailY + 0.275f, 0f,  0.98f, 0.82f, 0.30f, 1f,
        };
        _capsMesh = new ShapeMesh(capsVertices, PrimitiveType.Triangles);

        // خط ذهبي على جنب المرجل
        float[] brassVerts =
        {
            0.23f, RailY + 0.115f, 0f,  0.95f, 0.78f, 0.24f, 1f,
            0.41f, RailY + 0.115f, 0f,  0.95f, 0.78f, 0.24f, 1f,
        };
        _brassLineMesh = new ShapeMesh(brassVerts, PrimitiveType.Lines);

        // 4. القبة الذهبية + الكشاف + مخروط النور + شباك الكابينة
        _domeMesh = Shapes.CreateEllipse(
            new Vector2(0.285f, RailY + 0.165f), 0.028f, 0.026f,
            new Vector4(1.00f, 0.88f, 0.32f, 1f),
            new Vector4(0.80f, 0.56f, 0.12f, 1f), 20, filled: true);

        _headlightNoseMesh = Shapes.CreateEllipse(
            new Vector2(0.41f, RailY + 0.108f), 0.025f, 0.056f,
            new Vector4(0.95f, 0.78f, 0.25f, 1f),
            new Vector4(0.35f, 0.38f, 0.44f, 1f), 20, filled: true);

        float[] beamVerts =
        {
            0.425f, RailY + 0.135f, 0f,  1.0f, 0.96f, 0.68f, 0.48f,
            1.250f, RailY + 0.340f, 0f,  1.0f, 0.96f, 0.68f, 0.00f,
            1.250f, RailY - 0.040f, 0f,  1.0f, 0.96f, 0.68f, 0.00f,
        };
        _headlightBeamMesh = new ShapeMesh(beamVerts, PrimitiveType.Triangles);

        float[] dayWinVerts =
        {
            0.135f, RailY + 0.115f, 0f,  0.62f, 0.86f, 0.98f, 1f,
            0.205f, RailY + 0.115f, 0f,  0.62f, 0.86f, 0.98f, 1f,
            0.205f, RailY + 0.190f, 0f,  0.85f, 0.96f, 1.00f, 1f,
            0.135f, RailY + 0.115f, 0f,  0.62f, 0.86f, 0.98f, 1f,
            0.205f, RailY + 0.190f, 0f,  0.85f, 0.96f, 1.00f, 1f,
            0.135f, RailY + 0.190f, 0f,  0.85f, 0.96f, 1.00f, 1f,
        };
        _cabDayWindowMesh = new ShapeMesh(dayWinVerts, PrimitiveType.Triangles);

        float[] nightWinVerts =
        {
            0.135f, RailY + 0.115f, 0f,  1.0f, 0.82f, 0.28f, 1f,
            0.205f, RailY + 0.115f, 0f,  1.0f, 0.82f, 0.28f, 1f,
            0.205f, RailY + 0.190f, 0f,  1.0f, 0.96f, 0.65f, 1f,
            0.135f, RailY + 0.115f, 0f,  1.0f, 0.82f, 0.28f, 1f,
            0.205f, RailY + 0.190f, 0f,  1.0f, 0.96f, 0.65f, 1f,
            0.135f, RailY + 0.190f, 0f,  1.0f, 0.96f, 0.65f, 1f,
        };
        _cabNightWindowMesh = new ShapeMesh(nightWinVerts, PrimitiveType.Triangles);

        // 5. إنشاء العربة القابلة للتكرار
        _carriage = new Carriage();

        // 6. العجلة البسيطة (دايرة + إطار خارجي أبيض + خطين + عشان يبان الدوران)
        _wheelFillMesh = Shapes.CreateCircle(
            Vector2.Zero, WheelRadius,
            new Vector4(0.75f, 0.22f, 0.18f, 1f),
            new Vector4(0.20f, 0.22f, 0.26f, 1f), 24, filled: true);

        _wheelRimMesh = Shapes.CreateCircle(
            Vector2.Zero, WheelRadius,
            Vector4.One, new Vector4(0.82f, 0.86f, 0.92f, 1f), 24, filled: false);

        float sr = WheelRadius * 0.85f;
        float[] spokeVerts =
        {
            -sr,  0f, 0f,  0.88f, 0.90f, 0.94f, 1f,
             sr,  0f, 0f,  0.88f, 0.90f, 0.94f, 1f,
             0f, -sr, 0f,  0.88f, 0.90f, 0.94f, 1f,
             0f,  sr, 0f,  0.88f, 0.90f, 0.94f, 1f,
        };
        _wheelSpokesMesh = new ShapeMesh(spokeVerts, PrimitiveType.Lines);
    }

    public void Update(float dt, float speed)
    {
        // زاوية دوران العجل بتساوي المسافة اللي مشيها على نصف القطر (بالسالب عشان يلف لقدام مع اليمين)
        float distance = speed * dt;
        _wheelAngle -= distance / WheelRadius;
    }

    public void Draw(Shader shader, Vector4 worldTint, bool isNight)
    {
        // رسم العربيات بتكرار Carriage.cs
        foreach (float cx in CarriageXs)
        {
            _carriage.Draw(shader, cx, worldTint, isNight);
        }

        // رسم القاطرة
        shader.SetMatrix4("uModel", Matrix4.Identity);
        shader.SetVector4("uColorTint", worldTint);
        _redBodyMesh.Draw();
        _frontBoilerMesh.Draw();
        _capsMesh.Draw();
        _brassLineMesh.Draw();
        _domeMesh.Draw();
        _headlightNoseMesh.Draw();

        // بالليل نسيب شباك الكابينة منور ونرسم مخروط النور الشفاف قدام الكشاف
        if (isNight)
        {
            shader.SetVector4("uColorTint", Vector4.One);
            _cabNightWindowMesh.Draw();
            _headlightBeamMesh.Draw();
        }
        else
        {
            _cabDayWindowMesh.Draw();
        }

        // رسم العجل الـ 6 الدوّار
        shader.SetVector4("uColorTint", worldTint);
        foreach (float wx in WheelXs)
        {
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(
                new Vector2(wx, RailY + WheelRadius),
                rotationRadians: _wheelAngle));
            _wheelFillMesh.Draw();
            _wheelRimMesh.Draw();
            _wheelSpokesMesh.Draw();
        }
        shader.SetMatrix4("uModel", Matrix4.Identity);
    }

    public void Dispose()
    {
        _redBodyMesh.Dispose();
        _frontBoilerMesh.Dispose();
        _capsMesh.Dispose();
        _brassLineMesh.Dispose();
        _domeMesh.Dispose();
        _headlightNoseMesh.Dispose();
        _headlightBeamMesh.Dispose();
        _cabDayWindowMesh.Dispose();
        _cabNightWindowMesh.Dispose();
        _carriage.Dispose();
        _wheelFillMesh.Dispose();
        _wheelRimMesh.Dispose();
        _wheelSpokesMesh.Dispose();
    }
}
