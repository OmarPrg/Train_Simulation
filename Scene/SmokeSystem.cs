using MyTrainJourney.Core;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

/// <summary>
/// White steam smoke puffs rising from the chimney.
/// Spawn rate, upward speed, and puff size scale directly with engine Throttle!
/// </summary>
public sealed class SmokeSystem : IDisposable
{
    private sealed class SmokePuff
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Age;
        public float MaxLife;
        public float BaseScale;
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
        // - لما المحرك مطفي (0): يوقف خروج الدخان الجديد
        // - لما المحرك عالي (1): يطلع دخان أسرع، أكبر، وباندفاع أعلى!
        if (throttle > 0.02f)
        {
            float spawnInterval = Math.Clamp(0.42f - throttle * 0.34f, 0.07f, 0.42f);
            _spawnTimer -= dt;
            if (_spawnTimer <= 0f)
            {
                _spawnTimer = spawnInterval;
                float randomSpread = (float)(_rng.NextDouble() - 0.5) * 0.05f;
                _puffs.Add(new SmokePuff
                {
                    Position = ChimneyTip,
                    Velocity = new Vector2(randomSpread, 0.14f + throttle * 0.28f),
                    MaxLife = 1.1f + throttle * 0.6f,
                    BaseScale = 0.55f + throttle * 0.75f
                });
            }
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

    public void Draw(Shader shader, Vector4 worldTint)
    {
        foreach (var puff in _puffs)
        {
            float t = puff.Age / puff.MaxLife;
            float scale = puff.BaseScale * (0.65f + t * 2.0f);
            float alpha = (1f - t) * 0.80f;

            shader.SetMatrix4("uModel", Shapes.CreateModelMatrix2D(puff.Position, scale: new Vector2(scale)));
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
