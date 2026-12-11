using Sunny.Animation;
using UnityEngine;

namespace Sunny.FX
{
    public static class FxSpawner
    {
        /// <summary>Plays a one-shot sprite effect at a position and cleans it up afterwards.</summary>
        public static GameObject Play(SpriteClip clip, Vector3 position, int order = 20, bool flipX = false, float scale = 1f)
        {
            if (clip == null || clip.Count == 0) return null;
            var go = new GameObject($"FX_{clip.name}");
            go.transform.position = new Vector3(position.x, position.y, 0f);
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            sr.flipX = flipX;
            var anim = go.AddComponent<SpriteAnimator>();
            anim.Play(clip, true);
            if (clip.loop) Object.Destroy(go, 1f);
            else anim.Finished += _ => Object.Destroy(go);
            return go;
        }
    }
}
