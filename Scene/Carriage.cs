using MyTrainJourney.Core;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// عربة واحدة معمولة عند X = 0 عشان نرسمها كذا مرة بـ uModel بدل ما نكرر الكود
public sealed class Carriage : IDisposable
{
    private const float RailY = Track.RailY;

    private readonly ShapeMesh _bodyAndRoofMesh;
    private readonly ShapeMesh _couplerMesh;
    private readonly ShapeMesh _dayWindowsMesh;
    private readonly ShapeMesh _nightWindowsMesh;

    public Carriage()
    {
        // جسم العربة (عرض 0.26: من -0.13 إلى +0.13) + سقفها الرمادي
        float[] bodyVerts =
        {
            // الجسم الأزرق
            -0.13f, RailY + 0.044f, 0f,  0.12f, 0.45f, 0.68f, 1f,
             0.13f, RailY + 0.044f, 0f,  0.12f, 0.45f, 0.68f, 1f,
             0.13f, RailY + 0.175f, 0f,  0.22f, 0.64f, 0.86f, 1f,

            -0.13f, RailY + 0.044f, 0f,  0.12f, 0.45f, 0.68f, 1f,
             0.13f, RailY + 0.175f, 0f,  0.22f, 0.64f, 0.86f, 1f,
            -0.13f, RailY + 0.175f, 0f,  0.22f, 0.64f, 0.86f, 1f,

            // السقف الرمادي
            -0.145f, RailY + 0.175f, 0f,  0.18f, 0.22f, 0.28f, 1f,
             0.145f, RailY + 0.175f, 0f,  0.18f, 0.22f, 0.28f, 1f,
             0.145f, RailY + 0.198f, 0f,  0.32f, 0.36f, 0.44f, 1f,

            -0.145f, RailY + 0.175f, 0f,  0.18f, 0.22f, 0.28f, 1f,
             0.145f, RailY + 0.198f, 0f,  0.32f, 0.36f, 0.44f, 1f,
            -0.145f, RailY + 0.198f, 0f,  0.32f, 0.36f, 0.44f, 1f,
        };
        _bodyAndRoofMesh = new ShapeMesh(bodyVerts, PrimitiveType.Triangles);

        // وصلة أمامية لربط العربة باللي قدامها
        float[] couplerVerts =
        {
            0.13f, RailY + 0.065f, 0f,  0.22f, 0.24f, 0.28f, 1f,
            0.21f, RailY + 0.065f, 0f,  0.22f, 0.24f, 0.28f, 1f,
        };
        _couplerMesh = new ShapeMesh(couplerVerts, PrimitiveType.Lines);

        // 3 شبابيك متوزعة جوا العربة
        float[] winLefts = { -0.10f, -0.02f, 0.06f };
        var dayData = new List<float>();
        var nightData = new List<float>();
        foreach (float wl in winLefts)
        {
            float wr = wl + 0.055f;
            float wb = RailY + 0.095f;
            float wt = RailY + 0.152f;

            dayData.AddRange(new[]
            {
                wl, wb, 0f,  0.62f, 0.86f, 0.98f, 1f,
                wr, wb, 0f,  0.62f, 0.86f, 0.98f, 1f,
                wr, wt, 0f,  0.85f, 0.96f, 1.00f, 1f,
                wl, wb, 0f,  0.62f, 0.86f, 0.98f, 1f,
                wr, wt, 0f,  0.85f, 0.96f, 1.00f, 1f,
                wl, wt, 0f,  0.85f, 0.96f, 1.00f, 1f,
            });
            nightData.AddRange(new[]
            {
                wl, wb, 0f,  1.00f, 0.82f, 0.28f, 1f,
                wr, wb, 0f,  1.00f, 0.82f, 0.28f, 1f,
                wr, wt, 0f,  1.00f, 0.96f, 0.65f, 1f,
                wl, wb, 0f,  1.00f, 0.82f, 0.28f, 1f,
                wr, wt, 0f,  1.00f, 0.96f, 0.65f, 1f,
                wl, wt, 0f,  1.00f, 0.96f, 0.65f, 1f,
            });
        }
        _dayWindowsMesh = new ShapeMesh(dayData.ToArray(), PrimitiveType.Triangles);
        _nightWindowsMesh = new ShapeMesh(nightData.ToArray(), PrimitiveType.Triangles);
    }

    public void Draw(Shader shader, float centerX, Vector4 worldTint, bool isNight)
    {
        // بننقل العربة لمكان centerX ونرسمها، وبالليل نسيب الشبابيك منورة بلونها الأصلي
        shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(new Vector2(centerX, 0f)));
        shader.SetVector4("uColorTint", worldTint);
        _bodyAndRoofMesh.Draw();
        _couplerMesh.Draw();

        if (isNight)
        {
            shader.SetVector4("uColorTint", Vector4.One);
            _nightWindowsMesh.Draw();
        }
        else
        {
            _dayWindowsMesh.Draw();
        }
    }

    public void Dispose()
    {
        // بنمسح ذاكرة كارت الشاشة بتاعة العربة
        _bodyAndRoofMesh.Dispose();
        _couplerMesh.Dispose();
        _dayWindowsMesh.Dispose();
        _nightWindowsMesh.Dispose();
    }
}
