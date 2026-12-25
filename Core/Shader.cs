using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace MyTrainJourney.Core;

// الكلاس ده بيقرأ ملفات الـ GLSL ويشغلها على كارت الشاشة ويبعت لها الـ uniforms
public sealed class Shader : IDisposable
{
    public int Handle { get; }

    private readonly Dictionary<string, int> _uniformLocations = new();
    private bool _disposed;

    public Shader(string vertexPath, string fragmentPath)
    {
        // بنقرأ الكود بتاع الـ vertex والـ fragment ونترجمهم ونربطهم في program واحد
        string resolvedVert = ResolveRelativePath(vertexPath);
        string resolvedFrag = ResolveRelativePath(fragmentPath);

        string vertexSource = File.ReadAllText(resolvedVert);
        string fragmentSource = File.ReadAllText(resolvedFrag);

        int vertexShader = CompileShader(ShaderType.VertexShader, vertexSource, vertexPath);
        int fragmentShader = CompileShader(ShaderType.FragmentShader, fragmentSource, fragmentPath);

        Handle = GL.CreateProgram();
        GL.AttachShader(Handle, vertexShader);
        GL.AttachShader(Handle, fragmentShader);
        GL.LinkProgram(Handle);

        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int linkStatus);
        if (linkStatus == 0)
        {
            string log = GL.GetProgramInfoLog(Handle);
            GL.DeleteProgram(Handle);
            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);
            throw new Exception($"Shader program linking failed:\n{log}");
        }

        GL.DetachShader(Handle, vertexShader);
        GL.DetachShader(Handle, fragmentShader);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);

        // بنخزن أماكن الـ uniforms في Dictionary عشان ما نسألش OpenGL كل فريم
        CacheUniformLocations();
    }

    public void Use() => GL.UseProgram(Handle);

    public void SetMatrix4(string name, Matrix4 matrix)
    {
        if (_uniformLocations.TryGetValue(name, out int location))
        {
            GL.UniformMatrix4(location, false, ref matrix);
        }
    }

    public void SetVector4(string name, Vector4 value)
    {
        if (_uniformLocations.TryGetValue(name, out int location))
        {
            GL.Uniform4(location, value);
        }
    }

    private static int CompileShader(ShaderType type, string source, string label)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        GL.GetShader(shader, ShaderParameter.CompileStatus, out int status);
        if (status == 0)
        {
            string log = GL.GetShaderInfoLog(shader);
            GL.DeleteShader(shader);
            throw new Exception($"Error compiling {type} ({label}):\n{log}");
        }

        return shader;
    }

    private void CacheUniformLocations()
    {
        GL.GetProgram(Handle, GetProgramParameterName.ActiveUniforms, out int count);
        for (int i = 0; i < count; i++)
        {
            string key = GL.GetActiveUniform(Handle, i, out _, out _);
            _uniformLocations[key] = GL.GetUniformLocation(Handle, key);
        }
    }

    private static string ResolveRelativePath(string relativePath)
    {
        if (File.Exists(relativePath)) return relativePath;

        string appDirPath = Path.Combine(AppContext.BaseDirectory, relativePath);
        if (File.Exists(appDirPath)) return appDirPath;

        throw new FileNotFoundException($"Could not find shader file at '{relativePath}' or '{appDirPath}'.");
    }

    public void Dispose()
    {
        if (_disposed) return;
        GL.DeleteProgram(Handle);
        _disposed = true;
    }
}
