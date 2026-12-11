using UnityEngine;

namespace Sunny.Animation
{
    [CreateAssetMenu(menuName = "Sunny/Sprite Clip")]
    public sealed class SpriteClip : ScriptableObject
    {
        public Sprite[] frames = new Sprite[0];
        [Min(0.1f)] public float fps = 10f;
        public bool loop = true;

        public int Count => frames == null ? 0 : frames.Length;
        public float Duration => Count / Mathf.Max(0.1f, fps);
    }
}
