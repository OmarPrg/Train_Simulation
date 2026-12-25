using MyTrainJourney.Core;
using OpenTK.Mathematics;

namespace MyTrainJourney.Scene;

// الملف ده بيرتب كل طبقات المشهد من ورا لقدام ويربط الفيزياء بالحركة والصوت والدخان
public sealed class TrainScene : IDisposable
{
    private readonly Shader _shader;
    private readonly Sky _sky;
    private readonly Landscape _landscape;
    private readonly Ground _ground;
    private readonly Track _track;
    private readonly SteamTrain _train;
    private readonly TrainPhysics _physics;
    private readonly SmokeSystem _smoke;
    private readonly TrainAudio _audio;

    public TrainPhysics Physics => _physics;

    public TrainScene()
    {
        // هنا بنعمل shader وباقي طبقات المشهد كلها مرة واحدة
        _shader = new Shader("Shaders/shader.vert", "Shaders/shader.frag");
        _sky = new Sky();
        _landscape = new Landscape();
        _ground = new Ground();
        _track = new Track();
        _train = new SteamTrain();
        _physics = new TrainPhysics();
        _smoke = new SmokeSystem();
        _audio = new TrainAudio();
    }

    public void ToggleNight() => _sky.ToggleNight();
    public void ToggleMute() => _audio.ToggleMute();

    public void Update(float dt)
    {
        // 1. احسب الفيزياء (السرعة، القوة، العجلة، تأثير وزن الحمولة)
        _physics.Update(dt);

        // 2. حرّك القطار والعالم كله بنفس السرعة الحقيقية
        float move = _physics.Speed * dt;
        _train.Update(dt, _physics.Speed);
        _smoke.Update(dt, _physics.Throttle, _physics.Speed);
        _audio.Update(_physics.Throttle);
        _sky.Update(dt, _physics.Speed);
        _landscape.Update(move);
        _ground.Update(move);
        _track.Update(move);
    }

    public void Render(Vector2i clientSize)
    {
        _shader.Use();

        // بنظبط نسبة العرض للطول عشان الدواير (الشمس والعجل) ما تتمطش لما نكبر الشاشة
        float aspect = clientSize.Y > 0 ? (float)clientSize.X / clientSize.Y : 16f / 9f;
        Matrix4 projection = Matrix4.CreateOrthographicOffCenter(-aspect, aspect, -1f, 1f, -1f, 1f);

        _shader.SetMatrix4("uProjection", projection);
        _shader.SetMatrix4("uView", Matrix4.Identity);

        // بالليل نغمق باقي العالم شوية، وفي النهار نسيب الألوان عادية
        Vector4 worldTint = _sky.IsNight ? new Vector4(0.36f, 0.42f, 0.62f, 1f) : Vector4.One;

        // الترتيب من ورا لقدام مهم عشان كل حاجة تغطي اللي وراها صح
        _sky.Draw(_shader);
        _landscape.Draw(_shader, worldTint);
        _ground.DrawBase(_shader, worldTint);
        _track.Draw(_shader, worldTint);
        _train.Draw(_shader, worldTint, _sky.IsNight);
        _smoke.Draw(_shader, worldTint, _physics.Speed);
        _ground.DrawGrass(_shader, worldTint);
    }

    public void Dispose()
    {
        _audio.Dispose();
        _smoke.Dispose();
        _train.Dispose();
        _sky.Dispose();
        _landscape.Dispose();
        _ground.Dispose();
        _track.Dispose();
        _shader.Dispose();
    }
}
