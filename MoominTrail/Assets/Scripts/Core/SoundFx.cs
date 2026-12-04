using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Synthesizes every sound at startup: soft music-box / kalimba plucks, grass footsteps,
/// a gentle valley lullaby and misty meadow ambience (wind, soft stream, distant birds).
/// The project ships no audio files, so there is no audio licence to track.
/// The long loops are rendered on a worker thread and start playing when ready.
/// </summary>
public sealed class SoundFx : MonoBehaviour
{
    const int Rate = 44100;
    const int LoopRate = 22050;
    const int VoiceCount = 6;
    const float MusicVolume = 0.26f;
    const float AmbienceVolume = 0.34f;

    static SoundFx instance;
    static bool muted;

    AudioSource[] voices;
    int nextVoice;
    AudioSource music;
    AudioSource ambience;
    Task<float[]> musicTask;
    Task<float[]> ambienceTask;

    AudioClip[] clicks;
    AudioClip step;
    AudioClip turn;
    AudioClip tick;
    AudioClip bump;
    AudioClip berry;
    AudioClip goal;
    AudioClip trap;
    AudioClip fail;

    public static bool Muted
    {
        get { return muted; }
    }

    public static bool ToggleMuted()
    {
        muted = !muted;
        AudioListener.volume = muted ? 0f : 1f;
        return muted;
    }

    public static void Click()
    {
        if (instance != null)
            instance.Play(instance.clicks[Random.Range(0, instance.clicks.Length)], 0.45f, 0f);
    }

    public static void Step() { Play(s => s.step, 0.55f, 0.12f); }
    public static void Turn() { Play(s => s.turn, 0.45f, 0.06f); }
    public static void Tick() { Play(s => s.tick, 0.35f, 0.04f); }
    public static void Bump() { Play(s => s.bump, 0.70f, 0.05f); }
    public static void Berry() { Play(s => s.berry, 0.60f, 0f); }
    public static void Goal() { Play(s => s.goal, 0.70f, 0f); }
    public static void Trap() { Play(s => s.trap, 0.65f, 0f); }
    public static void Fail() { Play(s => s.fail, 0.50f, 0f); }

    static void Play(System.Func<SoundFx, AudioClip> pick, float volume, float pitchJitter)
    {
        if (instance != null)
            instance.Play(pick(instance), volume, pitchJitter);
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        AudioListener.volume = muted ? 0f : 1f;

        voices = new AudioSource[VoiceCount];
        for (int i = 0; i < VoiceCount; i++)
            voices[i] = NewSource(false);
        music = NewSource(true);
        ambience = NewSource(true);

        BuildEffects();
        musicTask = Task.Run(() => RenderMusic());
        ambienceTask = Task.Run(() => RenderAmbience());
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    void Update()
    {
        if (musicTask != null && musicTask.IsCompleted)
        {
            if (musicTask.Status == TaskStatus.RanToCompletion)
                StartLoop(music, "Valley Lullaby", musicTask.Result, MusicVolume);
            musicTask = null;
        }

        if (ambienceTask != null && ambienceTask.IsCompleted)
        {
            if (ambienceTask.Status == TaskStatus.RanToCompletion)
                StartLoop(ambience, "Misty Meadow", ambienceTask.Result, AmbienceVolume);
            ambienceTask = null;
        }
    }

    AudioSource NewSource(bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        return source;
    }

    void Play(AudioClip clip, float volume, float pitchJitter)
    {
        if (clip == null)
            return;
        AudioSource voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;
        voice.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
        voice.PlayOneShot(clip, volume);
    }

    static void StartLoop(AudioSource source, string name, float[] data, float volume)
    {
        AudioClip clip = AudioClip.Create(name, data.Length, 1, LoopRate, false);
        clip.SetData(data, 0);
        source.clip = clip;
        source.volume = volume;
        source.Play();
    }

    void BuildEffects()
    {
        System.Random rng = new System.Random(11);

        // Soft kalimba / music-box UI clicks
        int[] clickNotes = { 81, 83, 86, 88, 91 };
        clicks = new AudioClip[clickNotes.Length];
        for (int i = 0; i < clickNotes.Length; i++)
        {
            float[] d = Buffer(0.55f, Rate);
            AddPluck(d, Rate, 0f, Midi(clickNotes[i]), 0.85f, 7f, false);
            AddPluck(d, Rate, 0.01f, Midi(clickNotes[i] + 12), 0.18f, 10f, false);
            clicks[i] = MakeClip("Click", d, 0.72f);
        }

        // Soft grass footstep
        float[] stepData = Buffer(0.16f, Rate);
        AddNoise(stepData, Rate, 0f, 0.16f, 0.75f, 38f, 0.18f, 0f, rng);
        AddSweep(stepData, Rate, 0f, 0.13f, 180f, 95f, 0.40f, 32f);
        step = MakeClip("Step", stepData, 0.7f);

        float[] turnData = Buffer(0.36f, Rate);
        AddSwish(turnData, Rate, 0f, 0.22f, 0.65f, rng);
        AddPluck(turnData, Rate, 0.05f, Midi(88), 0.28f, 12f, false);
        turn = MakeClip("Turn", turnData, 0.65f);

        float[] tickData = Buffer(0.12f, Rate);
        AddPluck(tickData, Rate, 0f, Midi(93), 0.55f, 18f, false);
        AddSweep(tickData, Rate, 0f, 0.08f, 1200f, 1100f, 0.25f, 80f);
        tick = MakeClip("Tick", tickData, 0.65f);

        // Gentle bump into a soft bush / rock
        float[] bumpData = Buffer(0.45f, Rate);
        AddSweep(bumpData, Rate, 0f, 0.38f, 140f, 55f, 0.75f, 12f);
        AddNoise(bumpData, Rate, 0f, 0.14f, 0.35f, 26f, 0.12f, 0f, rng);
        AddPluck(bumpData, Rate, 0.08f, Midi(62), 0.22f, 8f, false);
        bump = MakeClip("Bump", bumpData, 0.75f);

        // Berry chime: soft rising glockenspiel
        float[] berryData = Buffer(1.3f, Rate);
        AddPluck(berryData, Rate, 0.00f, Midi(86), 0.85f, 5f, false);
        AddPluck(berryData, Rate, 0.08f, Midi(90), 0.70f, 5f, false);
        AddPluck(berryData, Rate, 0.16f, Midi(93), 0.55f, 5f, false);
        AddPluck(berryData, Rate, 0.24f, Midi(98), 0.40f, 4.5f, false);
        berry = MakeClip("Berry", berryData, 0.75f);

        // Home at the blue house: warm major lullaby cadence
        float[] goalData = Buffer(3.0f, Rate);
        int[] arpeggio = { 69, 74, 78, 81, 86 };
        for (int i = 0; i < arpeggio.Length; i++)
            AddPluck(goalData, Rate, i * 0.13f, Midi(arpeggio[i]), 0.75f, 3.2f, false);
        AddPluck(goalData, Rate, 0.72f, Midi(81), 0.55f, 2.2f, false);
        AddPluck(goalData, Rate, 0.72f, Midi(86), 0.55f, 2.2f, false);
        AddPluck(goalData, Rate, 0.72f, Midi(90), 0.50f, 2.2f, false);
        AddPad(goalData, Rate, 0f, 2.8f, Midi(57), 0.16f);
        AddPad(goalData, Rate, 0.1f, 2.7f, Midi(64), 0.12f);
        AddPad(goalData, Rate, 0.2f, 2.6f, Midi(69), 0.10f);
        goal = MakeClip("Goal", goalData, 0.8f);

        // Soft splash into a puddle
        float[] trapData = Buffer(1.5f, Rate);
        AddNoise(trapData, Rate, 0f, 0.40f, 0.55f, 8f, 0.35f, 0.05f, rng);
        AddSweep(trapData, Rate, 0f, 0.30f, 520f, 140f, 0.40f, 7f);
        AddPluck(trapData, Rate, 0.28f, Midi(76), 0.45f, 4.5f, false);
        AddPluck(trapData, Rate, 0.48f, Midi(72), 0.45f, 4.5f, false);
        AddPluck(trapData, Rate, 0.68f, Midi(69), 0.40f, 4f, false);
        trap = MakeClip("Trap", trapData, 0.75f);

        float[] failData = Buffer(1.0f, Rate);
        AddPluck(failData, Rate, 0f, Midi(74), 0.55f, 5f, false);
        AddPluck(failData, Rate, 0.20f, Midi(69), 0.55f, 4.5f, false);
        fail = MakeClip("Fail", failData, 0.65f);
    }

    /// <summary>
    /// A 16-bar soft music-box lullaby in G major at 72 bpm: warm bass, gentle harp ostinato
    /// and a seeded pentatonic melody. Note tails wrap so the loop is seamless.
    /// </summary>
    static float[] RenderMusic()
    {
        const float beat = 0.833f;
        const int bars = 16;
        float[] data = Buffer(bars * 4 * beat, LoopRate);
        System.Random rng = new System.Random(1965);

        int[][] chords =
        {
            new[] { 55, 59, 62 }, new[] { 50, 55, 59 }, new[] { 52, 55, 59 }, new[] { 57, 60, 64 },
            new[] { 55, 59, 62 }, new[] { 50, 55, 59 }, new[] { 48, 52, 55 }, new[] { 57, 60, 64 },
            new[] { 52, 55, 59 }, new[] { 55, 59, 62 }, new[] { 50, 55, 59 }, new[] { 57, 60, 64 },
            new[] { 52, 55, 59 }, new[] { 48, 52, 55 }, new[] { 50, 55, 59 }, new[] { 55, 59, 62 },
        };
        int[] scale = { 71, 74, 76, 78, 81, 83, 86 };
        int[][] rhythms =
        {
            new[] { 0, 2, 4, 6 },
            new[] { 0, 3, 5 },
            new[] { 0, 2, 3, 5 },
            new[] { 0, 4 },
            new[] { 0, 2, 6 },
            new[] { 0, 3, 4, 7 },
        };
        int[] ostinato = { 0, 2, 1, 2, 0, 2, 1, 2 };

        int melodyIndex = 2;
        for (int bar = 0; bar < bars; bar++)
        {
            int[] chord = chords[bar];
            float barStart = bar * 4 * beat;

            int root = chord[0] - 12;
            while (root > 48)
                root -= 12;
            AddPluck(data, LoopRate, barStart, Midi(root), 0.42f, 1.1f, true);
            AddPluck(data, LoopRate, barStart + 2 * beat, Midi(root + 7), 0.30f, 1.3f, true);
            AddPad(data, LoopRate, barStart, 4f * beat, Midi(chord[0]), 0.06f);

            for (int e = 0; e < 8; e++)
                AddPluck(data, LoopRate, barStart + e * beat * 0.5f, Midi(chord[ostinato[e]] + 12), 0.09f, 2.8f, true);

            int[] rhythm = rhythms[bar == bars - 1 ? 3 : rng.Next(rhythms.Length)];
            for (int n = 0; n < rhythm.Length; n++)
            {
                int note;
                if (bar == bars - 1 && n == rhythm.Length - 1)
                    note = 71;
                else if (n == 0)
                    note = NearestChordTone(chord, scale[melodyIndex]);
                else
                {
                    melodyIndex = Mathf.Clamp(melodyIndex + rng.Next(-2, 3), 0, scale.Length - 1);
                    note = scale[melodyIndex];
                }
                melodyIndex = IndexOf(scale, note, melodyIndex);
                AddPluck(data, LoopRate, barStart + rhythm[n] * beat * 0.5f, Midi(note), 0.32f, 2.0f, true);
            }
        }

        Normalize(data, 0.72f);
        return data;
    }

    /// <summary>Soft misty wind, a quiet brook, and distant gentle bird calls.</summary>
    static float[] RenderAmbience()
    {
        const float seconds = 28f;
        const float fade = 0.9f;
        float[] raw = Buffer(seconds + fade, LoopRate);
        System.Random rng = new System.Random(9);

        float brown = 0f;
        float smooth = 0f;
        float stream = 0f;
        for (int i = 0; i < raw.Length; i++)
        {
            float t = i / (float)LoopRate;
            float white = (float)rng.NextDouble() * 2f - 1f;
            brown = brown * 0.988f + white * 0.012f;
            smooth += (brown - smooth) * 0.06f;
            stream += (white - stream) * 0.04f;
            float gust = (0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * t / 14f))
                * (0.8f + 0.2f * Mathf.Sin(2f * Mathf.PI * t / 5.5f + 1.2f));
            float brook = stream * (0.35f + 0.15f * Mathf.Sin(2f * Mathf.PI * t * 0.7f)) * 1.8f;
            raw[i] = smooth * gust * 5.2f + brook;
        }

        float[] calls = { 1.8f, 2.05f, 6.4f, 6.62f, 11.2f, 11.45f, 11.7f, 17.5f, 22.8f, 23.05f };
        for (int i = 0; i < calls.Length; i++)
        {
            float f0 = 1800f + (float)rng.NextDouble() * 700f;
            AddSweep(raw, LoopRate, calls[i], 0.10f, f0, f0 + 700f, 0.08f, 20f);
            AddSweep(raw, LoopRate, calls[i] + 0.06f, 0.08f, f0 + 600f, f0 + 200f, 0.05f, 24f);
        }

        int loopLength = (int)(seconds * LoopRate);
        int fadeLength = (int)(fade * LoopRate);
        float[] data = new float[loopLength];
        System.Array.Copy(raw, data, loopLength);
        for (int i = 0; i < fadeLength; i++)
        {
            float k = i / (float)fadeLength;
            data[i] = data[i] * k + raw[loopLength + i] * (1f - k);
        }

        Normalize(data, 0.45f);
        return data;
    }

    static int NearestChordTone(int[] chord, int target)
    {
        int best = target;
        int bestDistance = int.MaxValue;
        for (int i = 0; i < chord.Length; i++)
        {
            for (int octave = 0; octave <= 2; octave++)
            {
                int candidate = chord[i] + 12 * octave;
                int distance = Mathf.Abs(candidate - target);
                if (candidate >= 72 && candidate <= 90 && distance < bestDistance)
                {
                    best = candidate;
                    bestDistance = distance;
                }
            }
        }
        return best;
    }

    static int IndexOf(int[] scale, int note, int fallback)
    {
        int best = fallback;
        int bestDistance = int.MaxValue;
        for (int i = 0; i < scale.Length; i++)
        {
            int distance = Mathf.Abs(scale[i] - note);
            if (distance < bestDistance)
            {
                best = i;
                bestDistance = distance;
            }
        }
        return best;
    }

    static float Midi(float note)
    {
        return 440f * Mathf.Pow(2f, (note - 69f) / 12f);
    }

    static float[] Buffer(float seconds, int rate)
    {
        return new float[Mathf.CeilToInt(seconds * rate)];
    }

    static int Index(float[] data, int i, bool wrap)
    {
        if (wrap)
            return i % data.Length;
        return i < data.Length ? i : -1;
    }

    /// <summary>A music-box tine: fundamental, a fading octave and a faint inharmonic partial.</summary>
    static void AddPluck(float[] data, int rate, float start, float freq, float gain, float decay, bool wrap)
    {
        int s0 = (int)(start * rate);
        int length = (int)(rate * Mathf.Min(3f, 6.9f / decay));
        float w = 2f * Mathf.PI * freq / rate;
        for (int i = 0; i < length; i++)
        {
            int index = Index(data, s0 + i, wrap);
            if (index < 0)
                break;
            float t = i / (float)rate;
            float env = Mathf.Exp(-t * decay) * Mathf.Min(1f, t * 300f);
            float phase = w * i;
            float v = Mathf.Sin(phase)
                + 0.32f * Mathf.Sin(2f * phase) * Mathf.Exp(-t * decay * 1.8f)
                + 0.10f * Mathf.Sin(3.98f * phase) * Mathf.Exp(-t * decay * 3f);
            data[index] += v * env * gain;
        }
    }

    static void AddSweep(float[] data, int rate, float start, float duration, float f0, float f1, float gain, float decay)
    {
        int s0 = (int)(start * rate);
        int length = (int)(duration * rate);
        float phase = 0f;
        for (int i = 0; i < length; i++)
        {
            int index = Index(data, s0 + i, false);
            if (index < 0)
                break;
            float t = i / (float)rate;
            float f = Mathf.Lerp(f0, f1, t / duration);
            phase += 2f * Mathf.PI * f / rate;
            float env = Mathf.Exp(-t * decay) * Mathf.Min(1f, t * 400f);
            data[index] += Mathf.Sin(phase) * env * gain;
        }
    }

    /// <summary>Filtered noise. lowpass is a one-pole coefficient (smaller is darker).</summary>
    static void AddNoise(float[] data, int rate, float start, float duration, float gain, float decay, float lowpass, float highpass, System.Random rng)
    {
        int s0 = (int)(start * rate);
        int length = (int)(duration * rate);
        float low = 0f;
        float lower = 0f;
        for (int i = 0; i < length; i++)
        {
            int index = Index(data, s0 + i, false);
            if (index < 0)
                break;
            float t = i / (float)rate;
            float white = (float)rng.NextDouble() * 2f - 1f;
            low += (white - low) * lowpass;
            lower += (low - lower) * highpass;
            float env = Mathf.Exp(-t * decay) * Mathf.Min(1f, t * 500f);
            data[index] += (low - lower) * env * gain * 2f;
        }
    }

    static void AddSwish(float[] data, int rate, float start, float duration, float gain, System.Random rng)
    {
        int s0 = (int)(start * rate);
        int length = (int)(duration * rate);
        float low = 0f;
        float lower = 0f;
        for (int i = 0; i < length; i++)
        {
            int index = Index(data, s0 + i, false);
            if (index < 0)
                break;
            float t = i / (float)length;
            float white = (float)rng.NextDouble() * 2f - 1f;
            float cutoff = Mathf.Lerp(0.15f, 0.45f, t);
            low += (white - low) * cutoff;
            lower += (low - lower) * 0.05f;
            data[index] += (low - lower) * Mathf.Sin(Mathf.PI * t) * gain;
        }
    }

    static void AddPad(float[] data, int rate, float start, float duration, float freq, float gain)
    {
        int s0 = (int)(start * rate);
        int length = (int)(duration * rate);
        float w = 2f * Mathf.PI * freq / rate;
        for (int i = 0; i < length; i++)
        {
            int index = Index(data, s0 + i, false);
            if (index < 0)
                break;
            float t = i / (float)length;
            float env = Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 1.4f)) * (1f - t);
            data[index] += (Mathf.Sin(w * i) + 0.2f * Mathf.Sin(2f * w * i)) * env * gain;
        }
    }

    static void Normalize(float[] data, float peak)
    {
        float max = 0f;
        for (int i = 0; i < data.Length; i++)
            max = Mathf.Max(max, Mathf.Abs(data[i]));
        if (max < 1e-6f)
            return;
        float scale = peak / max;
        for (int i = 0; i < data.Length; i++)
            data[i] *= scale;
    }

    static AudioClip MakeClip(string name, float[] data, float peak)
    {
        Normalize(data, peak);
        AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
