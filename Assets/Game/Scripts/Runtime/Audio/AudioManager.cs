using System.Collections;
using Sunny.Core;
using UnityEngine;

namespace Sunny.Audio
{
    /// <summary>Plays music (with cross-fades) and a sound for every game event. Survives scene loads.</summary>
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] AudioBank bank;
        [SerializeField] AudioClip sceneMusic;
        [SerializeField, Range(0f, 1f)] float musicVolume = 0.5f;
        [SerializeField, Range(0f, 1f)] float sfxVolume = 0.8f;

        static AudioManager instance;
        AudioSource musicA, musicB;
        AudioSource[] voices;
        int nextVoice;
        float gemPitch = 1f;
        float lastGemTime = -10f;
        bool ducked;

        public static AudioManager Instance => instance;

        const string MusicKey = "settings.musicVolume";
        const string SfxKey = "settings.sfxVolume";

        /// <summary>Music volume 0..1, saved between sessions.</summary>
        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 0.5f);
            set
            {
                value = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(MusicKey, value);
                PlayerPrefs.Save();
                if (instance != null) { instance.musicVolume = value; instance.SetDucked(instance.ducked); }
            }
        }

        /// <summary>Sound-effects volume 0..1, saved between sessions.</summary>
        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxKey, 0.8f);
            set
            {
                value = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(SfxKey, value);
                PlayerPrefs.Save();
                if (instance != null) instance.sfxVolume = value;
            }
        }

        void Awake()
        {
            if (instance != null && instance != this)
            {
                instance.PlayMusic(sceneMusic);
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            musicVolume = MusicVolume;
            sfxVolume = SfxVolume;
            musicA = NewSource("MusicA", true);
            musicB = NewSource("MusicB", true);
            voices = new AudioSource[10];
            for (int i = 0; i < voices.Length; i++) voices[i] = NewSource("Sfx" + i, false);
            PlayMusic(sceneMusic);
        }

        AudioSource NewSource(string name, bool loop)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.ignoreListenerPause = true;
            return s;
        }

        void OnEnable() => GameEvents.Raised += OnEvent;
        void OnDisable() => GameEvents.Raised -= OnEvent;

        public static void Play(SfxId id, float volume = 1f, float pitch = 1f)
        {
            if (instance == null || instance.bank == null) return;
            var clip = instance.bank.Get(id);
            if (clip == null) return;
            var v = instance.voices[instance.nextVoice];
            instance.nextVoice = (instance.nextVoice + 1) % instance.voices.Length;
            v.pitch = pitch;
            v.volume = volume * instance.sfxVolume;
            v.clip = clip;
            v.Play();
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null) return;
            var current = musicA.isPlaying ? musicA : musicB;
            if (current.clip == clip && current.isPlaying) return;
            StopAllCoroutines();
            StartCoroutine(CrossFade(current, current == musicA ? musicB : musicA, clip));
        }

        public void PlayWin()
        {
            if (bank != null && bank.winMusic != null)
            {
                var current = musicA.isPlaying ? musicA : musicB;
                StopAllCoroutines();
                StartCoroutine(CrossFade(current, current == musicA ? musicB : musicA, bank.winMusic, false));
            }
        }

        IEnumerator CrossFade(AudioSource from, AudioSource to, AudioClip clip, bool loop = true)
        {
            to.clip = clip;
            to.loop = loop;
            to.volume = 0f;
            to.Play();
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.8f)
            {
                float target = musicVolume * (ducked ? 0.35f : 1f);
                to.volume = target * t;
                from.volume = Mathf.Min(from.volume, target * (1f - t));
                yield return null;
            }
            from.Stop();
            to.volume = musicVolume * (ducked ? 0.35f : 1f);
        }

        void SetDucked(bool value)
        {
            ducked = value;
            float v = musicVolume * (ducked ? 0.35f : 1f);
            if (musicA.isPlaying) musicA.volume = v;
            if (musicB.isPlaying) musicB.volume = v;
        }

        void OnEvent(GameEvent e, Vector3 at)
        {
            switch (e)
            {
                case GameEvent.Jump: Play(SfxId.Jump, 0.45f, Random.Range(0.96f, 1.04f)); break;
                case GameEvent.Land: Play(SfxId.Land, 0.35f); break;
                case GameEvent.Dash: Play(SfxId.Dash, 0.6f); break;
                case GameEvent.Stomp: Play(SfxId.Stomp, 0.8f); break;
                case GameEvent.EnemyKilled: Play(SfxId.EnemyDie, 0.7f, Random.Range(0.95f, 1.05f)); break;
                case GameEvent.PlayerHurt: Play(SfxId.Hurt, 0.8f); break;
                case GameEvent.PlayerDied: Play(SfxId.Death, 0.8f); break;
                case GameEvent.Respawned: Play(SfxId.Respawn, 0.6f); break;
                case GameEvent.Gem:
                    // Quick chains of gems climb in pitch, like a melody.
                    gemPitch = Time.unscaledTime - lastGemTime < 0.45f ? Mathf.Min(gemPitch + 0.045f, 1.6f) : 1f;
                    lastGemTime = Time.unscaledTime;
                    Play(SfxId.Gem, 0.45f, gemPitch);
                    break;
                case GameEvent.Star: Play(SfxId.Star, 0.9f); break;
                case GameEvent.Cherry: Play(SfxId.Cherry, 0.8f); break;
                case GameEvent.PowerUp: Play(SfxId.PowerUp, 0.8f); break;
                case GameEvent.Fireball: Play(SfxId.Fireball, 0.55f); break;
                case GameEvent.FireballHit: Play(SfxId.FireHit, 0.6f); break;
                case GameEvent.EnemyShot: Play(SfxId.EnemyShot, 0.35f); break;
                case GameEvent.CrateBroken: Play(SfxId.CrateBreak, 0.8f); break;
                case GameEvent.Checkpoint: Play(SfxId.Checkpoint, 0.8f); break;
                case GameEvent.LevelComplete: Play(SfxId.Win, 0.9f); PlayWin(); break;
                case GameEvent.UiMove: Play(SfxId.UiMove, 0.5f); break;
                case GameEvent.UiSelect: Play(SfxId.UiSelect, 0.6f); break;
                case GameEvent.UiBack: Play(SfxId.UiBack, 0.5f); break;
                case GameEvent.GemTally: Play(SfxId.Tally, 0.35f, 1f + Random.Range(0f, 0.1f)); break;
                case GameEvent.Pause: SetDucked(true); Play(SfxId.UiSelect, 0.5f); break;
                case GameEvent.Unpause: SetDucked(false); Play(SfxId.UiBack, 0.5f); break;
            }
        }
    }
}
