using UnityEngine;

// Procedurally synthesized sound effects and background music. No audio assets needed.
// Melodies use the hirajoshi scale for a traditional Japanese feel.
public static class GameAudio
{
    const int Rate = 44100;
    const float Tau = Mathf.PI * 2f;

    // Hirajoshi on A: A B C E F.
    static readonly float[] Scale = { 220f, 246.94f, 261.63f, 329.63f, 349.23f };

    static AudioSource effects;
    static AudioClip key, door, plate, gateOpen, gateClose, slash, clear, gameClear, levelStart;

    public static void Initialize(GameObject host)
    {
        effects = host.AddComponent<AudioSource>();
        effects.playOnAwake = false;

        AudioSource music = host.AddComponent<AudioSource>();
        music.clip = Music();
        music.loop = true;
        music.volume = 0.35f;
        music.Play();

        key = Bells("Key", new[] { Note(4, 2), Note(4, 4) }, 0.09f, 1.2f);
        door = Door();
        plate = WoodBlock("Plate", 420f, 0.25f);
        gateOpen = Bells("GateOpen", new[] { Note(3, 3), Note(3, 0), Note(3, 4), Note(4, 1) }, 0.06f, 1.4f);
        gateClose = WoodBlock("GateClose", 140f, 0.4f);
        slash = Slash();
        clear = Koto("Clear", new[] { Note(1, 0), Note(1, 2), Note(1, 3), Note(2, 0), Note(2, 3) }, 0.13f, 2f, false);
        gameClear = Koto("GameClear", new[] { Note(1, 0), Note(1, 1), Note(1, 2), Note(1, 3), Note(1, 4), Note(2, 0), Note(2, 2), Note(2, 3), Note(3, 0) }, 0.12f, 3f, true);
        levelStart = Koto("LevelStart", new[] { Note(0, 0), Note(1, 0) }, 0.02f, 1.5f, true);
    }

    public static void Key() { Play(key, 0.8f); }
    public static void DoorOpen() { Play(door, 0.9f); }
    public static void PlatePressed() { Play(plate, 0.7f); }
    public static void GateOpened() { Play(gateOpen, 0.7f); }
    public static void GateClosed() { Play(gateClose, 0.7f); }
    public static void Defeated() { Play(slash, 1f); }
    public static void LevelClear() { Play(clear, 0.9f); }
    public static void GameClear() { Play(gameClear, 1f); }
    public static void LevelStart() { Play(levelStart, 0.6f); }

    static void Play(AudioClip clip, float volume)
    {
        if (effects != null && clip != null)
            effects.PlayOneShot(clip, volume);
    }

    static float Note(int octave, int degree)
    {
        return Scale[degree] * Mathf.Pow(2f, octave - 1);
    }

    static AudioClip Koto(string name, float[] notes, float gap, float tail, bool withDrum)
    {
        float[] data = new float[(int)((notes.Length * gap + tail) * Rate)];
        for (int i = 0; i < notes.Length; i++)
            AddPluck(data, i * gap, notes[i], 0.5f, 3f);
        if (withDrum)
            AddTaiko(data, 0f, 0.8f);
        return Build(name, data);
    }

    static AudioClip Bells(string name, float[] notes, float gap, float tail)
    {
        float[] data = new float[(int)((notes.Length * gap + tail) * Rate)];
        for (int i = 0; i < notes.Length; i++)
            AddBell(data, i * gap, notes[i], 0.35f);
        return Build(name, data);
    }

    static AudioClip WoodBlock(string name, float frequency, float length)
    {
        float[] data = new float[(int)(length * Rate)];
        var random = new System.Random(1);
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / Rate;
            float tone = Mathf.Sin(Tau * frequency * t) * Mathf.Exp(-t * 28f);
            float click = (float)(random.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 300f) * 0.5f;
            data[i] = (tone + click) * 0.8f;
        }
        return Build(name, data);
    }

    static AudioClip Door()
    {
        float length = 0.55f;
        float[] data = new float[(int)(length * Rate)];
        var random = new System.Random(2);
        float filtered = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(random.NextDouble() * 2.0 - 1.0);
            filtered += (noise - filtered) * 0.08f;
            float envelope = Mathf.Sin(Mathf.Clamp01(t / 0.4f) * Mathf.PI);
            data[i] = filtered * envelope * 1.6f;

            float knock = t - 0.4f;
            if (knock > 0f)
                data[i] += Mathf.Sin(Tau * 180f * knock) * Mathf.Exp(-knock * 35f) * 0.6f;
        }
        return Build("Door", data);
    }

    static AudioClip Slash()
    {
        float length = 0.9f;
        float[] data = new float[(int)(length * Rate)];
        var random = new System.Random(3);
        float low = 0f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(random.NextDouble() * 2.0 - 1.0);
            low += (noise - low) * Mathf.Lerp(0.6f, 0.05f, Mathf.Clamp01(t / 0.18f));
            float high = noise - low;
            float envelope = t < 0.02f ? t / 0.02f : Mathf.Exp(-(t - 0.02f) * 18f);
            data[i] = high * envelope * 0.7f;
        }
        AddTaiko(data, 0.08f, 1f);
        return Build("Slash", data);
    }

    static AudioClip Music()
    {
        float length = 24f;
        float[] data = new float[(int)(length * Rate)];
        float root = Note(0, 0) * 0.5f;
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / Rate;
            float swell = 0.6f + 0.4f * Mathf.Sin(Tau * t / length * 2f);
            data[i] = (Mathf.Sin(Tau * root * t) + 0.5f * Mathf.Sin(Tau * root * 1.5f * t) + 0.25f * Mathf.Sin(Tau * root * 2f * t + Mathf.Sin(Tau * 0.25f * t))) * 0.06f * swell;
        }

        var random = new System.Random(7);
        for (float beat = 0.5f; beat < length - 2.5f; beat += 0.75f)
        {
            if (random.NextDouble() < 0.45)
                continue;

            int octave = random.NextDouble() < 0.7 ? 1 : 2;
            AddPluck(data, beat, Note(octave, random.Next(Scale.Length)), 0.18f, 2.2f);
        }

        for (float bar = 0f; bar < length; bar += 6f)
            AddTaiko(data, bar, 0.25f);

        return Build("Music", data, false);
    }

    static void AddPluck(float[] data, float start, float frequency, float volume, float decay)
    {
        int offset = (int)(start * Rate);
        int count = Mathf.Min(data.Length - offset, (int)(2.5f * Rate));
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / Rate;
            float attack = Mathf.Clamp01(t / 0.004f);
            float bend = frequency * (1f + 0.01f * Mathf.Exp(-t * 20f));
            float s = Mathf.Sin(Tau * bend * t) * Mathf.Exp(-t * decay)
                    + 0.5f * Mathf.Sin(Tau * bend * 2f * t) * Mathf.Exp(-t * decay * 1.8f)
                    + 0.25f * Mathf.Sin(Tau * bend * 3f * t) * Mathf.Exp(-t * decay * 3f);
            data[offset + i] += s * attack * volume;
        }
    }

    static void AddBell(float[] data, float start, float frequency, float volume)
    {
        int offset = (int)(start * Rate);
        int count = data.Length - offset;
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / Rate;
            float s = Mathf.Sin(Tau * frequency * t) * Mathf.Exp(-t * 4f)
                    + 0.6f * Mathf.Sin(Tau * frequency * 2.76f * t) * Mathf.Exp(-t * 7f)
                    + 0.3f * Mathf.Sin(Tau * frequency * 5.4f * t) * Mathf.Exp(-t * 12f);
            data[offset + i] += s * Mathf.Clamp01(t / 0.002f) * volume;
        }
    }

    static void AddTaiko(float[] data, float start, float volume)
    {
        int offset = (int)(start * Rate);
        int count = Mathf.Min(data.Length - offset, (int)(0.8f * Rate));
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / Rate;
            phase += Tau * Mathf.Lerp(55f, 110f, Mathf.Exp(-t * 25f)) / Rate;
            data[offset + i] += Mathf.Sin(phase) * Mathf.Exp(-t * 6f) * volume;
        }
    }

    static AudioClip Build(string name, float[] data, bool normalize = true)
    {
        float peak = 0f;
        for (int i = 0; i < data.Length; i++)
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));

        float gain = normalize || peak > 1f ? 0.9f / Mathf.Max(peak, 0.0001f) : 1f;
        for (int i = 0; i < data.Length; i++)
            data[i] *= gain;

        AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
