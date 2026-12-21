using System.Collections.Generic;
using UnityEngine;

public enum SoundId
{
    Jump, Drop, Hurt, Stomp, EnemyHit, EnemyDie, BossHit, BossRoar, Slam, Power, Win, Lose, Gate, Locked, Bounce, Splash, Heal, Select
}

/// <summary>Efectos de sonido sintetizados por código (ondas cuadradas, triangulares, ruido...).</summary>
public static class SoundFx
{
    private enum Wave { Square, Triangle, Saw, Noise }
    private const int SampleRate = 22050;

    private static readonly Dictionary<SoundId, AudioClip> clips = new Dictionary<SoundId, AudioClip>();
    private static AudioSource source;

    public static void Play(SoundId id, float volume = 1f)
    {
        Ensure();
        if (!clips.TryGetValue(id, out var clip) || clip == null) return;
        source.pitch = 1f + Random.Range(-0.05f, 0.05f);
        source.PlayOneShot(clip, volume);
    }

    private static void Ensure()
    {
        if (source == null)
        {
            var go = new GameObject("SoundFx");
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0.55f;
        }
        if (clips.Count == 0) BuildAll();
    }

    private static void BuildAll()
    {
        clips[SoundId.Jump] = Make("jump", Wave.Square, 0.22f, (280, 620, 0.14f));
        clips[SoundId.Drop] = Make("drop", Wave.Triangle, 0.4f, (988, 988, 0.05f), (1319, 1319, 0.12f));
        clips[SoundId.Hurt] = Make("hurt", Wave.Saw, 0.28f, (320, 90, 0.3f));
        clips[SoundId.Stomp] = Make("stomp", Wave.Triangle, 0.5f, (260, 70, 0.13f));
        clips[SoundId.EnemyHit] = Make("ehit", Wave.Noise, 0.2f, (500, 500, 0.07f));
        clips[SoundId.EnemyDie] = Make("edie", Wave.Square, 0.2f, (500, 120, 0.22f));
        clips[SoundId.BossHit] = Make("bhit", Wave.Saw, 0.3f, (200, 60, 0.25f));
        clips[SoundId.BossRoar] = Make("roar", Wave.Saw, 0.32f, (120, 50, 0.7f));
        clips[SoundId.Slam] = Make("slam", Wave.Noise, 0.5f, (200, 200, 0.28f));
        clips[SoundId.Power] = Make("power", Wave.Square, 0.2f, (523, 523, 0.07f), (659, 659, 0.07f), (784, 784, 0.07f), (1047, 1047, 0.2f));
        clips[SoundId.Win] = Make("win", Wave.Square, 0.2f, (523, 523, 0.12f), (659, 659, 0.12f), (784, 784, 0.12f), (1047, 1047, 0.5f));
        clips[SoundId.Lose] = Make("lose", Wave.Triangle, 0.45f, (392, 392, 0.2f), (330, 330, 0.2f), (262, 262, 0.2f), (196, 98, 0.6f));
        clips[SoundId.Gate] = Make("gate", Wave.Noise, 0.4f, (150, 150, 0.5f));
        clips[SoundId.Bounce] = Make("bounce", Wave.Triangle, 0.5f, (180, 720, 0.22f));
        clips[SoundId.Splash] = Make("splash", Wave.Noise, 0.35f, (400, 400, 0.22f));
        clips[SoundId.Heal] = Make("heal", Wave.Triangle, 0.45f, (523, 523, 0.08f), (784, 784, 0.08f), (1047, 1047, 0.18f));
        clips[SoundId.Select] = Make("select", Wave.Square, 0.12f, (660, 880, 0.06f));
        clips[SoundId.Locked] = Make("locked", Wave.Square, 0.18f, (200, 200, 0.08f), (150, 150, 0.14f));
    }

    private static float Osc(Wave w, float phase, System.Random rnd)
    {
        switch (w)
        {
            case Wave.Square: return phase < 0.5f ? 1f : -1f;
            case Wave.Triangle: return 4f * Mathf.Abs(phase - 0.5f) - 1f;
            case Wave.Saw: return 2f * phase - 1f;
            default: return (float)(rnd.NextDouble() * 2.0 - 1.0);
        }
    }

    private static AudioClip Make(string name, Wave wave, float volume, params (float f0, float f1, float dur)[] segs)
    {
        float total = 0f;
        foreach (var s in segs) total += s.dur;
        var data = new float[(int)(total * SampleRate)];
        var rnd = new System.Random(7);
        int idx = 0;
        float phase = 0f;
        foreach (var seg in segs)
        {
            int len = (int)(seg.dur * SampleRate);
            for (int i = 0; i < len && idx < data.Length; i++)
            {
                float t = i / (float)len;
                float f = Mathf.Lerp(seg.f0, seg.f1, t);
                phase += f / SampleRate;
                phase -= Mathf.Floor(phase);
                float env = Mathf.Pow(1f - t, 1.4f) * Mathf.Min(1f, i / (SampleRate * 0.004f));
                data[idx++] = Osc(wave, phase, rnd) * env * volume;
            }
        }
        var clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
        clip.SetData(data, 0);
        clip.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return clip;
    }
}
