using Sunny.Animation;
using Sunny.Core;
using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>Stays put and spits a seed at the player when they are in range (piranha plant).</summary>
    public sealed class Shooter : Enemy
    {
        [SerializeField] float interval = 2.2f;
        [SerializeField] float range = 9f;
        [SerializeField] float shotDelay = 0.25f;
        [SerializeField] EnemyProjectile projectile;
        [SerializeField] Vector2 muzzle = new Vector2(1.1f, 1.6f);
        [SerializeField] SpriteClip idle, attack;

        float timer = 1f;
        float shootAt = -1f;
        int dir = -1;

        void Update()
        {
            var p = Player;
            if (p == null) return;
            Vector2 d = p.position - transform.position;
            bool inRange = Mathf.Abs(d.x) < range && Mathf.Abs(d.y) < 5f;
            if (shootAt < 0f)
            {
                dir = d.x >= 0f ? 1 : -1;
                Face(dir);
            }
            timer -= Time.deltaTime;
            if (inRange && timer <= 0f && shootAt < 0f)
            {
                visual.Play(attack, true);
                shootAt = shotDelay;
                timer = interval;
            }
            if (shootAt >= 0f)
            {
                shootAt -= Time.deltaTime;
                if (shootAt < 0f)
                {
                    var pos = transform.position + new Vector3(muzzle.x * dir, muzzle.y, 0f);
                    var shot = Instantiate(projectile, pos, Quaternion.identity);
                    shot.Launch(new Vector2(dir, 0f));
                    GameEvents.Raise(GameEvent.EnemyShot, pos);
                }
            }
            if (visual.Current == attack && visual.IsFinished) visual.Play(idle);
        }
    }
}
