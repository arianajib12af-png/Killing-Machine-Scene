using UnityEngine;

namespace LanternHollow
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        private AudioSource sfxSource;
        private AudioSource bgmSource;

        private AudioClip singleShotClip;
        private AudioClip rapidShotClip;
        private AudioClip zombieSpawnClip;
        private AudioClip zombieDeathClip;
        private AudioClip playerDeathClip;
        private AudioClip bgmClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.volume = 0.55f;

            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.volume = 0.14f;

            GenerateClips();

            bgmSource.clip = bgmClip;
            bgmSource.Play();
        }

        public void PlaySingleShot() => sfxSource.PlayOneShot(singleShotClip, 0.65f);
        public void PlayRapidShot() => sfxSource.PlayOneShot(rapidShotClip, 0.45f);
        public void PlayZombieSpawn() => sfxSource.PlayOneShot(zombieSpawnClip, 0.35f);
        public void PlayZombieDeath() => sfxSource.PlayOneShot(zombieDeathClip, 0.65f);
        public void PlayPlayerDeath() => sfxSource.PlayOneShot(playerDeathClip, 0.85f);

        private void GenerateClips()
        {
            // Deep punchy sci-fi rifle shot
            singleShotClip = CreateToneClip("SingleShot", 0.16f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 24f);
                float punch = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(260f, 55f, t / dur) * t);
                float snap = Random.Range(-0.25f, 0.25f) * Mathf.Exp(-t * 50f);
                return (punch * 0.85f + snap) * env;
            });

            // Clean soft laser pulse for rapid fire
            rapidShotClip = CreateToneClip("RapidShot", 0.07f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 42f);
                float freq = Mathf.Lerp(680f, 220f, t / dur);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f * env;
            });

            // Subtle low radar/growl cue when enemy spawns
            zombieSpawnClip = CreateToneClip("ZombieSpawn", 0.22f, (t, dur) =>
            {
                float env = Mathf.Sin(Mathf.PI * (t / dur));
                float freq = Mathf.Lerp(140f, 180f, t / dur);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.4f * env;
            });

            // Satisfying low pop/impact when zombie dies
            zombieDeathClip = CreateToneClip("ZombieDeath", 0.24f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 14f);
                float freq = Mathf.Lerp(170f, 45f, t / dur);
                float pop = Random.Range(-0.2f, 0.2f) * Mathf.Exp(-t * 30f);
                return (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.8f + pop) * env;
            });

            // Dramatic descending power-down on player death
            playerDeathClip = CreateToneClip("PlayerDeath", 0.8f, (t, dur) =>
            {
                float env = 1f - (t / dur);
                float freq = Mathf.Lerp(280f, 48f, t / dur);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.75f * env;
            });

            // Soft cinematic heartbeat synth loop (4 seconds)
            bgmClip = CreateToneClip("SciFiBGM", 4.0f, (t, dur) =>
            {
                float beat = Mathf.Exp(-((t % 1.0f) * 4.5f));
                float pad = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.35f + Mathf.Sin(2f * Mathf.PI * 164.8f * t) * 0.2f;
                float bass = Mathf.Sin(2f * Mathf.PI * 65.4f * t) * 0.45f * beat;
                return (pad * 0.4f + bass);
            });
        }

        private AudioClip CreateToneClip(string name, float duration, System.Func<float, float, float> sampleFn)
        {
            int sampleRate = 44100;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                data[i] = Mathf.Clamp(sampleFn(t, duration), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
