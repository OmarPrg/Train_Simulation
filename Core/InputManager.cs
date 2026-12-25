using MyTrainJourney.Scene;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace MyTrainJourney.Core;

// مسؤول عن قراءة أوامر الكيبورد وتنفيذها على المشهد والفيزياء بدل ما تبقى مزدحمة جوه Game.cs
public sealed class InputManager
{
    // بيرجع true لو المستخدم ضغط Esc عشان اللعبة تقفل
    public bool Update(KeyboardState keyboard, TrainScene scene, float dt)
    {
        if (keyboard.IsKeyDown(Keys.Escape))
            return true;

        // N بيقلب ليل ونهار (IsKeyPressed عشان ضغطة واحدة مش تكرر)
        if (keyboard.IsKeyPressed(Keys.N))
            scene.ToggleNight();

        // تحكم الكيبورد في قوة الموتور والفرامل ووزن الحمولة
        var p = scene.Physics;
        if (keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D))
            p.Throttle = Math.Clamp(p.Throttle + 0.8f * dt, 0f, 1f);

        if (keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A))
            p.Throttle = Math.Clamp(p.Throttle - 0.8f * dt, 0f, 1f);

        p.Brake = (keyboard.IsKeyDown(Keys.Space) || keyboard.IsKeyDown(Keys.S)) ? 1f : 0f;

        // E و Q بيزودوا وينقصوا الحمولة 50 طن من غير حد أقصى عشان نجرب القطار وهو تقيل ومش قادر يتحرك
        if (keyboard.IsKeyPressed(Keys.E))
            p.CargoMass += 50f;

        if (keyboard.IsKeyPressed(Keys.Q))
            p.CargoMass = Math.Max(0f, p.CargoMass - 50f);

        if (keyboard.IsKeyPressed(Keys.R))
            p.Reset();

        if (keyboard.IsKeyPressed(Keys.M))
            scene.ToggleMute();

        return false;
    }
}
