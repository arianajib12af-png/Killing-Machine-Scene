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
            sfxSource.volume = 0.5f;

            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.volume = 0.2f;

            GenerateClips();

            bgmSource.clip = bgmClip;
            bgmSource.Play();
        }

        public void PlaySingleShot() => sfxSource.PlayOneShot(singleShotClip, 0.6f);
        public void PlayRapidShot() => sfxSource.PlayOneShot(rapidShotClip, 0.45f);
        public void PlayZombieSpawn() => sfxSource.PlayOneShot(zombieSpawnClip, 0.5f);
        public void PlayZombieDeath() => sfxSource.PlayOneShot(zombieDeathClip, 0.7f);
        public void PlayPlayerDeath() => sfxSource.PlayOneShot(playerDeathClip, 0.9f);

        private void GenerateClips()
        {
            singleShotClip = CreateToneClip("SingleShot", 0.14f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 28f);
                float freq = Mathf.Lerp(520f, 110f, t / dur);
                float noise = Random.Range(-0.4f, 0.4f);
                return (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f + noise) * env;
            });

            rapidShotClip = CreateToneClip("RapidShot", 0.08f, (t, dur) =>
            {
                float env = Mathf.Exp(-t * 45f);
                float freq = Mathf.Lerp(950f, 280f, t / dur);
                return Mathf.Sign(Mathf.Sin(2f * Mathf.PI * freq * t)) * 0.45f * env;
            });

            zombieSpawnClip = CreateToneClip("ZombieSpawn", 0.35f, (t, dur) =>
            {
                float env = Mathf.Sin(Mathf.PI * (t / dur));
                float freq = Mathf.Lerp(95f, 145f, t / dur);
                return (Mathf.Sin(2f * Mathf.PI * freq * t) + Mathf.Sin(2f * Mathf.PI * (freq * 1.03f) * t)) * 0.35f * env;
            });

            zombieDeathClip = CreateToneClip("ZombieDeath", 0.3f, (t, dur) =>
            {
                float env = 1f - (t / dur);
                float freq = Mathf.Lerp(210f, 55f, t / dur);
                float crunch = Random.Range(-0.3f, 0.3f);
                return (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.6f + crunch) * env;
            });

            playerDeathClip = CreateToneClip("PlayerDeath", 0.75f, (t, dur) =>
            {
                float env = 1f - (t / dur);
                float freq = Mathf.Lerp(320f, 40f, t / dur);
                return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.8f * env;
            });

            // Dark sci-fi ambient synth drone (4-second seamless loop)
            bgmClip = CreateToneClip("SciFiBGM", 4.0f, (t, dur) =>
            {
                float pulse = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * 0.5f * t);
                float bass = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.5f;
                float fifth = Mathf.Sin(2f * Mathf.PI * 82.4f * t) * 0.3f;
                float sub = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.15f * Mathf.Sin(2f * Mathf.PI * 1.0f * t);
                return (bass + fifth + sub) * pulse;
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
