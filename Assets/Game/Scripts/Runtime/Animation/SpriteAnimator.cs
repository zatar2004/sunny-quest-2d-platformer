using System;
using UnityEngine;

namespace Sunny.Animation
{
    /// <summary>Plays <see cref="SpriteClip"/>s on a SpriteRenderer using scaled time (so hit-stop freezes it).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteAnimator : MonoBehaviour
    {
        [SerializeField] SpriteClip startClip;
        [SerializeField] float speed = 1f;

        SpriteRenderer sr;
        SpriteClip clip;
        float elapsed;
        bool finishedRaised;

        public event Action<SpriteClip> Finished;
        public SpriteClip Current => clip;
        public bool IsFinished => clip != null && AnimationClock.IsFinished(elapsed, clip.fps, clip.Count, clip.loop);
        public float Speed { get => speed; set => speed = value; }
        public SpriteRenderer Renderer => sr != null ? sr : (sr = GetComponent<SpriteRenderer>());

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            if (startClip != null) Play(startClip, true);
        }

        public void Play(SpriteClip next, bool restart = false)
        {
            if (next == null) return;
            if (next == clip && !restart) return;
            clip = next;
            elapsed = 0f;
            finishedRaised = false;
            Apply();
        }

        void Update()
        {
            if (clip == null) return;
            elapsed += Time.deltaTime * speed;
            Apply();
            if (!finishedRaised && IsFinished)
            {
                finishedRaised = true;
                Finished?.Invoke(clip);
            }
        }

        void Apply()
        {
            if (clip == null || clip.Count == 0) return;
            Renderer.sprite = clip.frames[AnimationClock.FrameAt(elapsed, clip.fps, clip.Count, clip.loop)];
        }
    }
}
