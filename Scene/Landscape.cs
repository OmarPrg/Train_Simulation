using MyTrainJourney.Core;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// الجبال والتلال والأشجار الثابتة (من غير تمايل) وكل طبقة ليها سرعة parallax مختلفة
public sealed class Landscape : IDisposable
{
    private const float TileWidth = 3.6f;
    private const float WrapHalfWidth = 3.2f;
    private const float TrackRailY = -0.35f;

    private readonly ShapeMesh _mountainTileMesh;
    private readonly ShapeMesh _hillTileMesh;
    private readonly ShapeMesh _treeTrunkMesh;
    private readonly ShapeMesh _treeFoliageMesh;

    private readonly List<float> _treeXs = new();
    private float _mountainScroll;
    private float _hillScroll;

    public Landscape()
    {
        // 1. الجبال البعيدة (3 مثلثات بقمم ثلج)
        float[] mountainVertices =
        {
            0.0f, TrackRailY, 0.0f,  0.34f, 0.42f, 0.56f, 1.0f,
            1.5f, TrackRailY, 0.0f,  0.34f, 0.42f, 0.56f, 1.0f,
            0.75f, 0.48f,     0.0f,  0.90f, 0.94f, 0.99f, 1.0f,

            1.1f, TrackRailY, 0.0f,  0.34f, 0.42f, 0.56f, 1.0f,
            2.6f, TrackRailY, 0.0f,  0.34f, 0.42f, 0.56f, 1.0f,
            1.85f, 0.58f,     0.0f,  0.92f, 0.96f, 1.00f, 1.0f,

            2.2f, TrackRailY, 0.0f,  0.34f, 0.42f, 0.56f, 1.0f,
            3.6f, TrackRailY, 0.0f,  0.34f, 0.42f, 0.56f, 1.0f,
            2.90f, 0.40f,     0.0f,  0.88f, 0.92f, 0.98f, 1.0f,
        };
        _mountainTileMesh = new ShapeMesh(mountainVertices, PrimitiveType.Triangles);

        // 2. التلال الخضراء
        float[] hillVertices =
        {
            0.0f, TrackRailY, 0.0f,  0.18f, 0.50f, 0.24f, 1.0f,
            1.4f, TrackRailY, 0.0f,  0.18f, 0.50f, 0.24f, 1.0f,
            0.7f,  0.08f,     0.0f,  0.34f, 0.74f, 0.40f, 1.0f,

            1.1f, TrackRailY, 0.0f,  0.18f, 0.50f, 0.24f, 1.0f,
            2.6f, TrackRailY, 0.0f,  0.18f, 0.50f, 0.24f, 1.0f,
            1.85f, 0.16f,     0.0f,  0.34f, 0.74f, 0.40f, 1.0f,

            2.2f, TrackRailY, 0.0f,  0.18f, 0.50f, 0.24f, 1.0f,
            3.6f, TrackRailY, 0.0f,  0.18f, 0.50f, 0.24f, 1.0f,
            2.90f, 0.10f,     0.0f,  0.34f, 0.74f, 0.40f, 1.0f,
        };
        _hillTileMesh = new ShapeMesh(hillVertices, PrimitiveType.Triangles);

        // 3. شجرة صنوبر ثابتة (بدون تمايل)
        float[] trunkVertices =
        {
            -0.025f, 0.00f, 0.0f,  0.36f, 0.22f, 0.10f, 1.0f,
             0.025f, 0.00f, 0.0f,  0.36f, 0.22f, 0.10f, 1.0f,
            -0.025f, 0.14f, 0.0f,  0.46f, 0.28f, 0.14f, 1.0f,
             0.025f, 0.14f, 0.0f,  0.46f, 0.28f, 0.14f, 1.0f,
        };
        _treeTrunkMesh = new ShapeMesh(trunkVertices, PrimitiveType.TriangleStrip);

        float[] foliageVertices =
        {
            -0.14f, 0.12f, 0.0f,  0.08f, 0.34f, 0.14f, 1.0f,
             0.14f, 0.12f, 0.0f,  0.08f, 0.34f, 0.14f, 1.0f,
             0.00f, 0.34f, 0.0f,  0.16f, 0.56f, 0.24f, 1.0f,

            -0.11f, 0.26f, 0.0f,  0.09f, 0.38f, 0.16f, 1.0f,
             0.11f, 0.26f, 0.0f,  0.09f, 0.38f, 0.16f, 1.0f,
             0.00f, 0.48f, 0.0f,  0.20f, 0.64f, 0.28f, 1.0f,
        };
        _treeFoliageMesh = new ShapeMesh(foliageVertices, PrimitiveType.Triangles);

        for (float x = -WrapHalfWidth; x <= WrapHalfWidth; x += 0.95f)
        {
            _treeXs.Add(x);
        }
    }

    public void Update(float move)
    {
        // الجبال أبطأ حاجة (0.12) والتلال وسط (0.30) والشجر أسرع (0.70) عشان يعمل إحساس العمق (parallax)
        _mountainScroll = (_mountainScroll + move * 0.12f) % TileWidth;
        _hillScroll = (_hillScroll + move * 0.30f) % TileWidth;

        // الأشجار تلف من الشمال لليمين لما تخرج بره الشاشة
        for (int i = 0; i < _treeXs.Count; i++)
        {
            _treeXs[i] -= move * 0.70f;
            if (_treeXs[i] < -WrapHalfWidth)
            {
                _treeXs[i] += WrapHalfWidth * 2f;
            }
        }
    }

    public void Draw(Shader shader, Vector4 tint)
    {
        shader.SetVector4("uColorTint", tint);

        // نرسم 3 نسخ جنب بعض (شمال، وسط، يمين) عشان الشاشة تفضل مليانة تمامًا بدون أي قطع
        for (int copy = -1; copy <= 1; copy++)
        {
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(new Vector2(-_mountainScroll + copy * TileWidth, 0f)));
            _mountainTileMesh.Draw();
        }

        for (int copy = -1; copy <= 1; copy++)
        {
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(new Vector2(-_hillScroll + copy * TileWidth, 0f)));
            _hillTileMesh.Draw();
        }

        // بنكرر الشجرة الواحدة في كل مكان جوا _treeXs
        foreach (float x in _treeXs)
        {
            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(new Vector2(x, TrackRailY)));
            _treeTrunkMesh.Draw();
            _treeFoliageMesh.Draw();
        }

        shader.SetMatrix4("uModel", Matrix4.Identity);
    }

    public void Dispose()
    {
        _mountainTileMesh.Dispose();
        _hillTileMesh.Dispose();
        _treeTrunkMesh.Dispose();
        _treeFoliageMesh.Dispose();
    }
}
