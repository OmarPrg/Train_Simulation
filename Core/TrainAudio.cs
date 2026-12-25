using System.Text;
using OpenTK.Audio.OpenAL;

namespace MyTrainJourney.Core;

// صوت الموتور بس بـ OpenAL
// الصوت والسرعة بتاعته (Gain و Pitch) بيزيدوا ويقلوا حسب قوة الموتور Throttle
public sealed class TrainAudio : IDisposable
{
    private ALDevice _device;
    private ALContext _context;
    private bool _initialized;
    private bool _disposed;

    private int _engineBuffer;
    private int _engineSource;

    public bool IsMuted { get; private set; }

    public TrainAudio()
    {
        try
        {
            ALBase.RegisterOpenALResolver();

            _device = ALC.OpenDevice(null);
            if (_device == ALDevice.Null) return;

            _context = ALC.CreateContext(_device, (int[]?)null);
            if (_context == ALContext.Null || !ALC.MakeContextCurrent(_context))
            {
                ALC.CloseDevice(_device);
                _device = ALDevice.Null;
                return;
            }

            _engineBuffer = LoadWavBuffer("Assets/Audio/train_move.wav");
            _engineSource = AL.GenSource();
            AL.Source(_engineSource, ALSourcei.Buffer, _engineBuffer);
            AL.Source(_engineSource, ALSourceb.Looping, true);
            AL.Source(_engineSource, ALSourcef.Gain, 0f);
            AL.SourcePlay(_engineSource);

            _initialized = true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"OpenAL audio disabled: {ex.Message}");
            _initialized = false;
        }
    }

    public void ToggleMute() => IsMuted = !IsMuted;

    public void Update(float throttle)
    {
        if (!_initialized) return;

        // لو المستخدم كتم الصوت نوقفه خالص، غير كده يفضل صوت هادي حتى لو Throttle = 0 كأن القطار داير على الواقف
        if (IsMuted)
        {
            AL.Source(_engineSource, ALSourcef.Gain, 0f);
            return;
        }

        // بنربط علو الصوت (Gain) وسرعته (Pitch) بقوة الموتور Throttle (مع صوت idle بسيط عند 0)
        float t = Math.Clamp(throttle, 0f, 1f);
        AL.Source(_engineSource, ALSourcef.Gain, 0.14f + t * 0.81f);
        AL.Source(_engineSource, ALSourcef.Pitch, 0.60f + t * 0.85f);
    }

    private static int LoadWavBuffer(string relativePath)
    {
        // بتقرأ ملف WAV وتطلع منه الـ channels والـ sampleRate والبيانات وتبعتها لـ OpenAL
        string path = ResolveAudioPath(relativePath);
        using var fs = File.OpenRead(path);
        using var br = new BinaryReader(fs);

        string riff = Encoding.ASCII.GetString(br.ReadBytes(4));
        br.ReadInt32();
        string wave = Encoding.ASCII.GetString(br.ReadBytes(4));
        if (riff != "RIFF" || wave != "WAVE")
        {
            throw new InvalidDataException($"Invalid WAV file: {relativePath}");
        }

        short channels = 1;
        int sampleRate = 22050;
        short bitsPerSample = 16;
        byte[] pcmData = Array.Empty<byte>();

        while (fs.Position + 8 <= fs.Length)
        {
            string chunkId = Encoding.ASCII.GetString(br.ReadBytes(4));
            int chunkSize = br.ReadInt32();

            if (chunkId == "fmt ")
            {
                long endPos = fs.Position + chunkSize;
                br.ReadInt16();
                channels = br.ReadInt16();
                sampleRate = br.ReadInt32();
                br.ReadInt32();
                br.ReadInt16();
                bitsPerSample = br.ReadInt16();
                fs.Position = endPos;
            }
            else if (chunkId == "data")
            {
                pcmData = br.ReadBytes(chunkSize);
                break;
            }
            else
            {
                fs.Position += chunkSize + (chunkSize % 2);
            }
        }

        ALFormat format = (channels, bitsPerSample) switch
        {
            (1, 8) => ALFormat.Mono8,
            (1, 16) => ALFormat.Mono16,
            (2, 8) => ALFormat.Stereo8,
            (2, 16) => ALFormat.Stereo16,
            _ => throw new NotSupportedException($"Unsupported WAV format: {channels}ch, {bitsPerSample}bit")
        };

        int buffer = AL.GenBuffer();
        AL.BufferData(buffer, format, pcmData, sampleRate);
        return buffer;
    }

    private static string ResolveAudioPath(string relativePath)
    {
        if (File.Exists(relativePath)) return relativePath;

        string appDirPath = Path.Combine(AppContext.BaseDirectory, relativePath);
        if (File.Exists(appDirPath)) return appDirPath;

        string parentPath = Path.Combine("..", relativePath);
        if (File.Exists(parentPath)) return parentPath;

        throw new FileNotFoundException($"Could not find audio file '{relativePath}'.");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (!_initialized) return;
        try
        {
            AL.SourceStop(_engineSource);
            AL.DeleteSource(_engineSource);
            AL.DeleteBuffer(_engineBuffer);
            ALC.MakeContextCurrent(ALContext.Null);
            if (_context != ALContext.Null) ALC.DestroyContext(_context);
            if (_device != ALDevice.Null) ALC.CloseDevice(_device);
        }
        catch
        {
            // Ignore cleanup errors on shutdown.
        }
    }
}
