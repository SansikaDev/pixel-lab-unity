using UnityEngine;

public class IntenseMusic : MonoBehaviour
{
    const double Bpm = 178.0;

    double sampleRate;
    double time;
    double bassPhase;
    double leadPhase;

    static readonly double[] BassNotes =
    {
        55.00, 55.00, 82.41, 55.00,
        73.42, 55.00, 65.41, 55.00,
        87.31, 55.00, 73.42, 65.41,
        49.00, 55.00, 82.41, 73.42
    };

    static readonly double[] LeadNotes =
    {
        440.00, 523.25, 659.25, 587.33,
        523.25, 440.00, 392.00, 493.88,
        659.25, 587.33, 523.25, 440.00,
        349.23, 392.00, 493.88, 523.25
    };

    void Awake()
    {
        sampleRate = AudioSettings.outputSampleRate;
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0.9f;
        source.dopplerLevel = 0f;

        var samples = AudioSettings.outputSampleRate;
        var clip = AudioClip.Create("music-driver", samples, 1, samples, false);
        clip.SetData(new float[samples], 0);
        source.clip = clip;
        source.Play();
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        var beat = 60.0 / Bpm;
        var stepLength = beat / 4.0;

        for (var i = 0; i < data.Length; i += channels)
        {
            var step = (int)(time / stepLength);
            var stepIndex = step & 15;
            var sinceStep = time - step * stepLength;
            var sinceBeat = time % beat;
            var beatInBar = (time / beat) % 4.0;

            var kickEnv = Mathf.Exp((float)(-sinceBeat * 16.0));
            var kickPitch = 150.0 - sinceBeat * 280.0;
            var kick = Mathf.Sin((float)(sinceBeat * kickPitch * Mathf.PI * 2.0)) * kickEnv * 0.95f;

            var snare = 0f;
            var snareSlot = beatInBar >= 1.0 && beatInBar < 1.18 || beatInBar >= 3.0 && beatInBar < 3.18;
            if (snareSlot)
            {
                var snareT = beatInBar >= 3.0 ? beatInBar - 3.0 : beatInBar - 1.0;
                var noise = Hash((int)(time * sampleRate) * 17 + stepIndex);
                snare = noise * Mathf.Exp((float)(-snareT * 22.0)) * 0.55f;
            }

            var hatT = sinceStep / stepLength;
            var hatNoise = Hash((int)(time * sampleRate) * 13 + 3);
            var hatEnv = Mathf.Exp((float)(-hatT * (stepIndex % 2 == 0 ? 38.0 : 18.0)));
            var hat = hatNoise * hatEnv * (stepIndex % 4 == 2 ? 0.28f : 0.16f);

            var bassNote = BassNotes[stepIndex];
            bassPhase += bassNote / sampleRate;
            var bassSaw = (float)(bassPhase % 1.0) * 2f - 1f;
            var bassEnv = Mathf.Exp((float)(-hatT * 7.0));
            var bass = bassSaw * bassEnv * 0.42f;

            var leadNote = LeadNotes[(step / 2) & 15];
            leadPhase += leadNote / sampleRate;
            var leadSaw = (float)(leadPhase % 1.0) * 2f - 1f;
            var leadGate = (stepIndex % 2 == 0 ? 1f : 0.35f) * Mathf.Exp((float)(-hatT * 5.0));
            var lead = leadSaw * leadGate * 0.22f;

            var pump = 1f - kickEnv * 0.72f;
            var mixed = kick + snare + hat + (bass + lead) * pump;
            mixed = (float)System.Math.Tanh(mixed * 2.1);

            var left = mixed;
            var right = mixed * 0.94f + hat * 0.2f;
            if (channels == 1)
            {
                data[i] = left;
            }
            else
            {
                data[i] = left;
                data[i + 1] = right;
                for (var c = 2; c < channels; c++)
                    data[i + c] = mixed;
            }

            time += 1.0 / sampleRate;
        }
    }

    static float Hash(int n)
    {
        n = (n << 13) ^ n;
        var value = (n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff;
        return value / 1073741824f - 1f;
    }
}
