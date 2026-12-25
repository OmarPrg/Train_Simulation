namespace MyTrainJourney.Scene;

// معادلات حركة القطار (قانون نيوتن التاني) - كلها حسابات C# عادية من غير OpenGL
// القوة الصافية = قوة الموتور - الفرامل - (احتكاك الوزن + احتكاك القضيب + مقاومة الهواء)
// العجلة = القوة الصافية / الكتلة الكلية  ،  والسرعة الجديدة = القديمة + العجلة * dt
public sealed class TrainPhysics
{
    public const float BaseTrainMass = 40f;    // وزن القطار فارغ (طن)
    public const float MaxEngineForce = 220f;  // أقصى قوة للموتور
    public const float MaxBrakeForce = 260f;   // أقصى قوة للفرامل
    public const float MaxSpeed = 3.2f;        // أقصى سرعة

    // المدخلات (يتحكم فيها الكيبورد أو الـ HUD)
    public float Throttle { get; set; } = 0.35f; // 0 .. 1
    public float Brake { get; set; } = 0.0f;     // 0 .. 1
    public float CargoMass { get; set; } = 20f;  // طن

    // المخرجات (الحسابات الفيزيائية الحية)
    public float TotalMass => BaseTrainMass + CargoMass;
    public float EngineForce { get; private set; }
    public float BrakeForce { get; private set; }
    public float FrictionForce { get; private set; }
    public float NetForce { get; private set; }
    public float Acceleration { get; private set; }
    public float Speed { get; private set; }

    public void Update(float dt)
    {
        EngineForce = Throttle * MaxEngineForce;
        BrakeForce = Brake * MaxBrakeForce;

        // احتكاك التدحرج بيزيد كل ما وزن القطار والحمولة يزيد (mu * m * g)
        // عند حمولة >= 840 طن (كتلة كلية >= 880 طن) الاحتكاك >= أقصى قوة موتور (220) فالقطار ما يقدرش يتحرك!
        float rollingForce = TotalMass * 0.25f;
        FrictionForce = rollingForce + Speed * 16f + Speed * Speed * 18f;

        // لو القطار واقف وقوة الموتور مش كفاية تتغلب على الفرامل والاحتكاك، يفضل واقف
        if (Speed <= 0.001f && EngineForce <= BrakeForce + rollingForce)
        {
            Speed = 0f;
            Acceleration = 0f;
            NetForce = 0f;
            return;
        }

        // قانون نيوتن الثاني: F_net = F_engine - F_brake - F_friction ، ثم a = F_net / m
        NetForce = EngineForce - BrakeForce - FrictionForce;
        Acceleration = NetForce / TotalMass;
        Speed = Math.Clamp(Speed + Acceleration * dt, 0f, MaxSpeed);
    }

    public void Reset()
    {
        Throttle = 0.35f;
        Brake = 0f;
        CargoMass = 20f;
        Speed = 0f;
        Acceleration = 0f;
        NetForce = 0f;
    }
}
