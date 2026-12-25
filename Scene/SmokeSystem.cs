using MyTrainJourney.Core;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// الدخان الأبيض اللي طالع من المدخنة — كثافته وحجمه وسرعته ماشيين مع قوة المحرك Throttle
public sealed class SmokeSystem : IDisposable
{
    private sealed class SmokePuff
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Age;
        public float MaxLife;
        public float BaseScale;
        public float BaseAlpha;
    }

    private static readonly Vector2 ChimneyTip = new(0.365f, Track.RailY + 0.285f);

    private readonly ShapeMesh _puffMesh;
    private readonly List<SmokePuff> _puffs = new();
    private readonly Random _rng = new();
    private float _spawnTimer;

    public SmokeSystem()
    {
        // دائرة بيضاء ناعمة الحواف (تتلاشى شفافيتها للخارج)
        _puffMesh = Shapes.CreateCircle(
            Vector2.Zero, 0.034f,
            new Vector4(0.97f, 0.98f, 1.00f, 0.80f),
            new Vector4(0.84f, 0.87f, 0.92f, 0.00f),
            segments: 20, filled: true);
    }

    public void Update(float dt, float throttle, float trainSpeed)
    {
        // تزامن الدخان مع قوة المحرك (Throttle):
        // - لما المحرك على 0 (واقف): يطلع دخان خفيف وبسيط كأنه شغال على الـ idle
        // - لما المحرك عالي (1): يطلع دخان أسرع، أكبر، وأتقل وباندفاع أعلى!
        float throttleLevel = Math.Clamp(throttle, 0f, 1f);
        float spawnInterval = Math.Clamp(0.58f - throttleLevel * 0.50f, 0.07f, 0.58f);
        _spawnTimer -= dt;
        if (_spawnTimer <= 0f)
        {
            _spawnTimer = spawnInterval;
            float randomSpread = (float)(_rng.NextDouble() - 0.5) * 0.05f;
            _puffs.Add(new SmokePuff
            {
                Position = ChimneyTip,
                Velocity = new Vector2(randomSpread, 0.12f + throttleLevel * 0.30f),
                MaxLife = 0.95f + throttleLevel * 0.75f,
                BaseScale = 0.40f + throttleLevel * 0.90f,
                BaseAlpha = 0.42f + throttleLevel * 0.38f
            });
        }

        // تحديث كل سحابة دخان موجودة وحذف المنتهية
        for (int i = _puffs.Count - 1; i >= 0; i--)
        {
            var puff = _puffs[i];
            puff.Age += dt;
            if (puff.Age >= puff.MaxLife)
            {
                _puffs.RemoveAt(i);
                continue;
            }

            // الدخان يرجع لورا مع حركة القطار ويكبر ويختفي
            puff.Position.X += (puff.Velocity.X - trainSpeed * 0.45f) * dt;
            puff.Position.Y += puff.Velocity.Y * dt;
        }
    }

    public void Draw(Shader shader, Vector4 worldTint, float trainSpeed)
    {
        // إمالة (Shearing) للدخان لورا حسب سرعة القطار باستخدام مصفوفة uModel في الـ Vertex Shader
        float shearX = -Math.Clamp(trainSpeed * 0.25f, 0f, 0.70f);

        foreach (var puff in _puffs)
        {
            float t = puff.Age / puff.MaxLife;
            float scale = puff.BaseScale * (0.65f + t * 2.0f);
            float alpha = (1f - t) * puff.BaseAlpha;

            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(
                puff.Position,
                scale: new Vector2(scale),
                shearX: shearX * t));
            shader.SetVector4("uColorTint", new Vector4(worldTint.X, worldTint.Y, worldTint.Z, alpha));
            _puffMesh.Draw();
        }
        shader.SetMatrix4("uModel", Matrix4.Identity);
    }

    public void Dispose()
    {
        _puffMesh.Dispose();
    }
}
