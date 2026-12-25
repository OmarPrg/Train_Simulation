# My Train Journey — 2D Interactive Train Simulation

مشروع مادة **Computer Graphics (IT381)** عبارة عن محاكاة تفاعلية ثنائية الأبعاد (2D) لقطار بخاري باستخدام **C#** و **OpenTK (OpenGL 3.3 Core)** مع فيزياء حركة مبنية على قانون نيوتن الثاني، ودخان متزامن مع قوة المحرك، وصوت محرك عبر **OpenAL**.

---

## 🚀 طريقة التشغيل (Setup & Run)

### المتطلبات
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- بطاقة رسوميات / Driver يدعم **OpenGL 3.3 Core**

### المكتبات المستخدمة (NuGet)
- `OpenTK` `4.8.2`
- `Silk.NET.OpenAL.Soft.Native` `1.23.1`

### خطوات التشغيل
```bash
dotnet restore
dotnet run
```

> عند الـ Build يتم نسخ ملفات `Shaders/`, `Assets/Audio/`, و `openal32.dll` تلقائيًا إلى مجلد التشغيل عبر `MyTrainJourney.csproj`.

---

## 🎮 أوامر التحكم (Keyboard Controls)

| المفتاح | الوظيفة |
|---|---|
| `Right` / `D` | زيادة قوة المحرك (`Throttle +`) |
| `Left` / `A` | تقليل قوة المحرك (`Throttle -`) |
| `Space` / `S` | ضغط الفرامل (`Brake`) |
| `E` | زيادة وزن الحمولة (`+50t` — بدون حد أقصى) |
| `Q` | تقليل وزن الحمولة (`-50t`) |
| `N` | التبديل بين النهار والليل (`Day / Night`) |
| `M` | كتم / تشغيل صوت المحرك (`Mute`) |
| `R` | إعادة ضبط الفيزياء (`Reset`) |
| `Esc` | إغلاق البرنامج |

> يتم عرض قراءات الفيزياء لحظيًا (`Speed`, `Accel`, `Force`, `Cargo`, `Total Mass`, `Throttle`, `Brake`) في عنوان النافذة (Window Title).

---

## ⚙️ نموذج الفيزياء (Physics Model)

تم تنفيذ معادلات الحركة في [Scene/TrainPhysics.cs](Scene/TrainPhysics.cs) بدون أي اعتماد على OpenGL:

- **الكتلة الكلية:** `TotalMass = BaseTrainMass (40t) + CargoMass`
- **قوة المحرك:** `EngineForce = Throttle × 220`
- **قوة الفرامل:** `BrakeForce = Brake × 260`
- **احتكاك التدحرج ومقاومة الهواء:**
  ```
  rollingForce  = TotalMass × 0.25
  FrictionForce = rollingForce + (Speed × 16) + (Speed² × 18)
  ```
- **قانون نيوتن الثاني:**
  ```
  NetForce     = EngineForce - BrakeForce - FrictionForce
  Acceleration = NetForce / TotalMass
  Speed        = Clamp(Speed + Acceleration × dt, 0, 3.2)
  ```
- **شرط التوقف عند الحمولة الزائدة:** إذا كان القطار واقفًا وكانت `EngineForce <= BrakeForce + rollingForce`، يظل ثابتًا. وعند **حمولة ≥ 840 طن** (كتلة كلية ≥ 880 طن) لا يستطيع القطار التحرك حتى على `100%` throttle.

---

## 🗂️ هيكل المشروع (Project Structure)

```text
example_project/
├── Program.cs                 # نقطة البداية وإنشاء نافذة OpenGL 3.3 Core (1280x720)
├── Game.cs                    # حلقة التحديث والرسم وأوامر الكيبورد
├── MyTrainJourney.csproj      # إعدادات المشروع والمكتبات ونسخ الـ Assets
├── Shaders/
│   ├── shader.vert            # Vertex Shader (uModel, uView, uProjection, Vertex Colors)
│   └── shader.frag            # Fragment Shader (uColorTint + Alpha)
├── Core/
│   ├── Shader.cs              # تحميل وترجمة وربط الـ Shaders
│   ├── Shapes.cs              # ShapeMesh + CreateLine / CreateCircle / CreateEllipse + 2D Matrix
│   ├── InputManager.cs        # قراءة أوامر الكيبورد وتنفيذها على المشهد والفيزياء
│   └── TrainAudio.cs          # تشغيل صوت المحرك عبر OpenAL ومزامنته مع Throttle
├── Scene/
│   ├── TrainScene.cs          # المنسق الرئيسي لكل الطبقات والكاميرا
│   ├── Sky.cs                 # السماء (نهار/ليل)، الشمس، القمر، النجوم، 4 سحب متحركة
│   ├── Landscape.cs           # الجبال والتلال (Parallax Wrapping) والأشجار
│   ├── Ground.cs              # الأرضية وخصلات الحشائش المتحركة
│   ├── Track.cs               # القضبان والفلنكات المتحركة
│   ├── Carriage.cs            # عربة ركاب قابلة لإعادة الاستخدام (عربتين)
│   ├── SteamTrain.cs          # القاطرة البخارية + الكشاف + 6 عجلات دوّارة
│   ├── TrainPhysics.cs        # معادلات الحركة وقانون نيوتن الثاني
│   └── SmokeSystem.cs         # نظام جزيئات الدخان المتزامن مع Throttle والـ Shearing
└── Assets/
    └── Audio/
        ├── train_move.wav     # صوت المحرك (CC0)
        └── ATTRIBUTION.txt    # توثيق المصدر والرخصة
```

---

## ✅ مطابقة متطلبات المشروع الأساسية (IT381)

| # | المتطلب | التنفيذ داخل المشروع |
|---|---|---|
| 1 | **OpenGL Primitives (≥ 4)** | 6 أنواع: `Points` (النجوم)، `Lines` (قضبان العجلات ووصلة العربات وخط القاطرة)، `LineLoop` (إطار العجلات)، `Triangles` (الجبال/الأشجار)، `TriangleStrip` (المستطيلات والشرائط)، `TriangleFan` (الدوائر والأشكال البيضاوية). |
| 2 | **Basic Shapes** | دوال `CreateLine`, `CreateCircle`, `CreateEllipse` داخل `Core/Shapes.cs`. |
| 3 | **Vertex Colors & Shaders** | `shader.vert` و `shader.frag` مع `aPosition`, `aColor`, `uColorTint`. |
| 4 | **Geometric Transformations** | `Translation`, `Rotation` (العجلات)، `Scaling` (الدخان)، و **`Shearing`** (ميل الدخان عكس اتجاه السرعة) عبر مصفوفة `uModel` داخل الـ Vertex Shader. |
| 5 | **Animation (`deltaTime`)** | جميع الحركات (Parallax، العجلات، الفلنكات، السحب، الدخان، الفيزياء) تعتمد على `dt` مع سقف `0.05s`. |
| 6 | **Interaction (≥ 3)** | 7 أوامر تحكم عبر الكيبورد (`Throttle`, `Brake`, `Cargo`, `Day/Night`, `Mute`, `Reset`, `Esc`). |
| 7 | **Scene Objects (≥ 6)** | أكثر من 8 عناصر (سماء، شمس/قمر/نجوم، سحب، جبال، تلال، أشجار، أرض وحشائش، قضبان وفلنكات، قاطرة، عربتين، دخان) بسرعات parallax مختلفة. |
| 8 | **Code Organization** | تقسيم منظم إلى `Core/`, `Scene/`, و `Shaders/` مع تعليقات واضحة. |
| 9 | **Creativity (≥ 2)** | محاكاة فيزياء نيوتن مع حمولة غير محدودة وتوقف القطار عند ≥ 840t + دخان وصوت OpenAL متزامنين مع قوة المحرك. |
| 10 | **GitHub** | مرفوع على مستودع GitHub لمتابعة مساهمات الفريق. |

---

## ⭐ الإضافات المميزة (Bonus)
- **Physics Simulation:** قوة محرك، فرامل، احتكاك تدحرج يعتمد على الكتلة، ومقاومة هواء.
- **Particle System:** دخان أبيض يتغير معدل توليده وحجمه وسرعته وميله (`Shearing`) مع الـ `Throttle` والـ `Speed`.
- **Day / Night Mode:** تبديل فوري بين النهار والليل مع تغيير إضاءة المشهد والشبابيك وتشغيل شعاع الكشاف الأمامي وإظهار القمر والنجوم.
- **Parallax Scrolling:** طبقات خلفية متكررة بسلاسة (3 نسخ لمنع أي قطع عند اللف).
- **Audio (OpenAL):** صوت محرك متزامن في الـ Gain والـ Pitch مع قوة المحرك، مع زر كتم `M`.
- **Resource Reuse & Resize:** إعادة استخدام نفس `Carriage.cs` لعربتين، وإعادة استخدام `ShapeMesh` مع `Dispose()`، ودعم تغيير حجم النافذة (`OnResize`).

---

## 📚 المصادر والتراخيص (References & Attribution)
- **OpenTK Documentation & Tutorials:** https://opentk.net/learn/
- **LearnOpenTK Source Code:** https://github.com/opentk/LearnOpenTK
- **C# OpenGL Examples (Rabbid76):** https://github.com/Rabbid76/c_sharp_opengl
- **Audio Asset (`Assets/Audio/train_move.wav`):** مأخوذ من *"R20-40-Constant Steam Train.wav"* — *Red Library: Trains* على Internet Archive، مرخّص **CC0 1.0 Public Domain** (التفاصيل في [Assets/Audio/ATTRIBUTION.txt](Assets/Audio/ATTRIBUTION.txt)).
