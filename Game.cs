using MyTrainJourney.Core;
using MyTrainJourney.Scene;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace MyTrainJourney;

public sealed class Game : GameWindow
{
    // كل الشغل والرسم جوا _scene وأوامر الكيبورد جوا _input عشان ملف Game يفضل خفيف ومنظم
    private TrainScene _scene = null!;
    private readonly InputManager _input = new();

    public Game(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeSettings)
        : base(gameWindowSettings, nativeSettings)
    {
    }

    protected override void OnLoad()
    {
        base.OnLoad();

        GL.ClearColor(0.22f, 0.58f, 0.90f, 1.0f);
        // بنفعّل الـ blend عشان الدخان ونور الكشاف يبقوا شفافين
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        _scene = new TrainScene();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        // لما نكبر أو نصغر النافذة مساحة الرسم تتظبط عليها
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        // بنحدد سقف للـ dt عشان لو النافذة اتعلقت ثانية القطار ما ينطش
        float dt = MathF.Min((float)args.Time, 0.05f);

        if (_input.Update(KeyboardState, _scene, dt))
        {
            Close();
            return;
        }

        _scene.Update(dt);

        // بنعرض قرايات الفيزياء لايف في عنوان النافذة فوق
        var p = _scene.Physics;
        Title = $"My Train | Speed: {p.Speed:0.00} | Accel: {p.Acceleration:0.00} | Force: {p.NetForce:0.0} | Cargo: {p.CargoMass:0}t (Total: {p.TotalMass:0}t) | Throttle: {p.Throttle * 100:0}% | Brake: {p.Brake * 100:0}%";
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);

        GL.Clear(ClearBufferMask.ColorBufferBit);
        _scene.Render(ClientSize);
        SwapBuffers();
    }

    protected override void OnUnload()
    {
        _scene.Dispose();
        base.OnUnload();
    }
}
