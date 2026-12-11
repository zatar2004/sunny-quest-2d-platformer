using UnityEngine;

namespace Sunny.Audio
{
    [CreateAssetMenu(menuName = "Sunny/Audio Bank")]
    public sealed class AudioBank : ScriptableObject
    {
        [Tooltip("Indexed by SfxId")]
        public AudioClip[] sfx = new AudioClip[0];
        public AudioClip titleMusic, levelMusic, winMusic;

        public AudioClip Get(SfxId id) => (int)id < sfx.Length ? sfx[(int)id] : null;
    }
}
