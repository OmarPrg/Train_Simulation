using MyTrainJourney.Scene;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace MyTrainJourney;

public sealed class Game : GameWindow
{
    private TrainScene _scene = null!;

    public Game(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
        : base(gameWindowSettings, nativeWindowSettings)
    {
    }

    protected override void OnLoad()
    {
        base.OnLoad();

        GL.ClearColor(0.22f, 0.58f, 0.90f, 1.0f);
        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        _scene = new TrainScene();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        if (KeyboardState.IsKeyDown(Keys.Escape))
        {
            Close();
            return;
        }

        if (KeyboardState.IsKeyPressed(Keys.N))
        {
            _scene.ToggleNight();
        }

        float dt = MathF.Min((float)args.Time, 0.05f);

        // التحكم في مقبض السرعة والفرامل ووزن الحمولة
        var p = _scene.Physics;
        if (KeyboardState.IsKeyDown(Keys.Right) || KeyboardState.IsKeyDown(Keys.D)) p.Throttle = Math.Clamp(p.Throttle + 0.8f * dt, 0f, 1f);
        if (KeyboardState.IsKeyDown(Keys.Left)  || KeyboardState.IsKeyDown(Keys.A)) p.Throttle = Math.Clamp(p.Throttle - 0.8f * dt, 0f, 1f);
        p.Brake = (KeyboardState.IsKeyDown(Keys.Space) || KeyboardState.IsKeyDown(Keys.S)) ? 1f : 0f;
        if (KeyboardState.IsKeyPressed(Keys.E)) p.CargoMass += 50f;
        if (KeyboardState.IsKeyPressed(Keys.Q)) p.CargoMass = Math.Max(0f, p.CargoMass - 50f);
        if (KeyboardState.IsKeyPressed(Keys.R)) p.Reset();
        if (KeyboardState.IsKeyPressed(Keys.M)) _scene.ToggleMute();

        _scene.Update(dt);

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