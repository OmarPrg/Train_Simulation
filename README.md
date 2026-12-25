# My Train Journey — OpenGL 3.3 Starter Workspace

This is your clean starting environment for learning and rebuilding the **Animated Train Journey** project from scratch using **C# (.NET 8)**, **OpenTK 4.8.2**, and **Modern OpenGL 3.3 Core Profile**.

## What Is Already Set Up
- `MyTrainJourney.csproj`: .NET 8 console project configured with `OpenTK 4.8.2` and shader output copying.
- `Program.cs`: Creates the `1280x720` OpenGL 3.3 Core window.
- `Core/Shader.cs`: Compiles and links GLSL vertex & fragment shaders and caches uniform locations.
- `Shaders/shader.vert` & `Shaders/shader.frag`: Starter GLSL 330 core shaders (`aPosition`, `aColor`, `uModel`, `uView`, `uProjection`, `uColorTint`).
- `Game.cs`: Minimal OpenGL loop drawing a starter colored triangle with `VAO` + `VBO`.
- `RunProject.bat`: Quick-launch script for Windows.

## How to Run
Double-click `RunProject.bat`, or run in PowerShell:
```powershell
dotnet run
```
Press `Esc` to close the window.

## Suggested Step-by-Step Rebuild Plan
1. **Step 1 — Reusable 2D Shapes (`Core/Shapes.cs`)**: Wrap VAO/VBO in `ShapeMesh` and write helpers for quads, triangles, lines, circles, and ellipses.
2. **Step 2 — 2D Orthographic Projection & Transforms**: Replace `Matrix4.Identity` with an aspect-correct orthographic projection and `CreateModelMatrix2D` (translate, rotate, scale, shear).
3. **Step 3 — Static World Layers**: Build the sky gradient, distant mountains, hills, meadow, river, tracks, and sleepers.
4. **Step 4 — Train Assembly & Animation**: Build the locomotive, wheels, connecting rods, carriages, spinning wheels, smoke puffs, and parallax scrolling.
5. **Step 5 — Input & Gameplay Physics**: Add `InputManager`, speed controls, camera zoom, and the interactive railway signal.
6. **Step 6 — Visual Polish & HUD**: Add river reflection (`Scale Y = -1`), Day/Night transition, stars, moon, headlight beam, rain particles, and interactive HUD controls.
7. **Step 7 — OpenAL Audio (`Core/TrainAudio.cs`)**: Add `Silk.NET.OpenAL.Soft.Native` and integrate sound effects.
