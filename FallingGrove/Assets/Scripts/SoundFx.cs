using System.Collections.Generic;
using UnityEngine;

// Makes every sound in code, so the project needs no audio files.
// Call SoundFx.Play(SoundFx.Sound.Coin) from any script.
// Soft wind and bird chirps start by themselves in every scene.
public class SoundFx : MonoBehaviour
{
    public enum Sound
    {
        Coin,
        Jump,
        Land,
        Hit,
        Thud,
        Start,
        GameOver,
        Chirp,
        Squeak,
        Pop,
    }

    const int Rate = 44100;
    const int Voices = 8;

    static SoundFx instance;
    static readonly Dictionary<Sound, AudioClip> clips = new Dictionary<Sound, AudioClip>();
    static readonly System.Random noise = new System.Random(7);

    AudioSource[] voices;
    int nextVoice;
    float nextChirp;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        Ensure();
    }

    public static void Play(Sound sound, float volume = 0.6f, float pitch = 1f)
    {
        Ensure().PlayNow(sound, volume, pitch);
    }

    static SoundFx Ensure()
    {
        if (instance != null)
            return instance;

        GameObject obj = new GameObject("Sound");
        DontDestroyOnLoad(obj);
        instance = obj.AddComponent<SoundFx>();
        return instance;
    }

    void Awake()
    {
        voices = new AudioSource[Voices];
        for (int i = 0; i < Voices; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
            voices[i].spatialBlend = 0f;
        }

        AudioSource wind = gameObject.AddComponent<AudioSource>();
        wind.clip = MakeWind();
        wind.loop = true;
        wind.volume = 0.16f;
        wind.spatialBlend = 0f;
        wind.Play();

        nextChirp = Random.Range(1f, 3f);
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    void Update()
    {
        // Unscaled time keeps the birds singing while the game-over screen pauses time.
        nextChirp -= Time.unscaledDeltaTime;
        if (nextChirp <= 0f)
        {
            PlayNow(Sound.Chirp, Random.Range(0.1f, 0.22f), Random.Range(0.85f, 1.3f));
            nextChirp = Random.Range(1.5f, 5f);
        }
    }

    void PlayNow(Sound sound, float volume, float pitch)
    {
        // Each sound gets its own voice, so changing the pitch never bends a sound that is already playing.
        AudioSource voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;
        voice.pitch = pitch;
        voice.PlayOneShot(Clip(sound), volume);
    }

    static AudioClip Clip(Sound sound)
    {
        if (clips.TryGetValue(sound, out AudioClip clip) && clip != null)
            return clip;

        clip = Make(sound);
        clips[sound] = clip;
        return clip;
    }

    static AudioClip Make(Sound sound)
    {
        float[] data;
        switch (sound)
        {
            case Sound.Coin:
                data = new float[Samples(0.36f)];
                Tone(data, 0f, 0.08f, 988f, 988f, 0.5f);
                Tone(data, 0.07f, 0.28f, 1319f, 1319f, 0.5f);
                break;
            case Sound.Jump:
                data = new float[Samples(0.2f)];
                Tone(data, 0f, 0.2f, 280f, 720f, 0.6f);
                break;
            case Sound.Land:
                data = new float[Samples(0.12f)];
                Tone(data, 0f, 0.12f, 150f, 60f, 0.7f);
                Noise(data, 0f, 0.05f, 0.15f);
                break;
            case Sound.Hit:
                data = new float[Samples(0.3f)];
                Tone(data, 0f, 0.3f, 220f, 70f, 0.7f);
                Noise(data, 0f, 0.12f, 0.45f);
                break;
            case Sound.Thud:
                data = new float[Samples(0.16f)];
                Tone(data, 0f, 0.16f, 180f, 65f, 0.7f);
                Noise(data, 0f, 0.04f, 0.2f);
                break;
            case Sound.Start:
                data = new float[Samples(0.5f)];
                Tone(data, 0f, 0.12f, 523f, 523f, 0.45f);
                Tone(data, 0.1f, 0.12f, 659f, 659f, 0.45f);
                Tone(data, 0.2f, 0.12f, 784f, 784f, 0.45f);
                Tone(data, 0.3f, 0.2f, 1047f, 1047f, 0.45f);
                break;
            case Sound.GameOver:
                data = new float[Samples(0.85f)];
                Tone(data, 0f, 0.22f, 392f, 392f, 0.5f);
                Tone(data, 0.2f, 0.22f, 330f, 330f, 0.5f);
                Tone(data, 0.4f, 0.45f, 262f, 240f, 0.5f);
                break;
            case Sound.Chirp:
                data = new float[Samples(0.32f)];
                Tone(data, 0f, 0.06f, 2600f, 3900f, 0.35f);
                Tone(data, 0.09f, 0.06f, 2800f, 4100f, 0.35f);
                Tone(data, 0.2f, 0.1f, 3800f, 2700f, 0.3f);
                break;
            case Sound.Squeak:
                data = new float[Samples(0.14f)];
                Tone(data, 0f, 0.07f, 700f, 1300f, 0.4f);
                Tone(data, 0.06f, 0.08f, 1300f, 900f, 0.35f);
                break;
            default:
                data = new float[Samples(0.08f)];
                Tone(data, 0f, 0.08f, 600f, 1000f, 0.5f);
                break;
        }

        AudioClip clip = AudioClip.Create(sound.ToString(), data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    // Adds a sine tone that slides from one pitch to another and fades out.
    static void Tone(float[] data, float start, float duration, float fromHz, float toHz, float volume)
    {
        int first = Samples(start);
        int count = Samples(duration);
        float phase = 0f;
        for (int i = 0; i < count && first + i < data.Length; i++)
        {
            float t = i / (float)count;
            float hz = Mathf.Lerp(fromHz, toHz, t);
            phase += 2f * Mathf.PI * hz / Rate;
            float attack = Mathf.Clamp01(i / (Rate * 0.005f));
            float fade = Mathf.Pow(1f - t, 2f);
            // A little of the next harmonic makes the tone sound brighter and more toy-like.
            float wave = Mathf.Sin(phase) + 0.25f * Mathf.Sin(phase * 2f);
            data[first + i] += wave * attack * fade * volume * 0.8f;
        }
    }

    static void Noise(float[] data, float start, float duration, float volume)
    {
        int first = Samples(start);
        int count = Samples(duration);
        for (int i = 0; i < count && first + i < data.Length; i++)
        {
            float fade = 1f - i / (float)count;
            data[first + i] += ((float)noise.NextDouble() * 2f - 1f) * fade * volume;
        }
    }

    // Soft, slowly swelling wind. The end blends into the start so the loop has no click.
    static AudioClip MakeWind()
    {
        int length = Samples(6f);
        int blend = Samples(0.5f);
        float[] raw = new float[length + blend];
        float low = 0f;
        float lower = 0f;
        for (int i = 0; i < raw.Length; i++)
        {
            float white = (float)noise.NextDouble() * 2f - 1f;
            low += (white - low) * 0.02f;
            lower += (low - lower) * 0.05f;
            float swell = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * i / length * 2f);
            raw[i] = lower * swell * 6f;
        }

        float[] data = new float[length];
        for (int i = 0; i < length; i++)
            data[i] = raw[i];
        for (int i = 0; i < blend; i++)
        {
            float t = i / (float)blend;
            data[i] = raw[i] * t + raw[length + i] * (1f - t);
        }

        AudioClip clip = AudioClip.Create("Wind", length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static int Samples(float seconds)
    {
        return Mathf.Max(1, Mathf.RoundToInt(seconds * Rate));
    }
}
