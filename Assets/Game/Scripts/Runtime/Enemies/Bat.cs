using Sunny.Animation;
using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>Hangs from a cave ceiling, wakes when the player passes below, chases for a while, then returns to roost.</summary>
    public sealed class Bat : Enemy
    {
        [SerializeField] SpriteClip hang, fly;
        [SerializeField] float wakeRange = 4f;
        [SerializeField] float speed = 3.6f;
        [SerializeField] float chaseTime = 2.2f;

        enum State { Hang, Chase, Return }
        State state;
        Vector3 roost;
        float timer;
        float rest;

        void Start()
        {
            roost = transform.position;
            visual.Play(hang);
        }

        void Update()
        {
            var p = Player;
            float dt = Time.deltaTime;
            rest -= dt;
            switch (state)
            {
                case State.Hang:
                    if (p != null && rest <= 0f)
                    {
                        Vector2 d = p.position - transform.position;
                        if (Mathf.Abs(d.x) < wakeRange && d.y < 0.5f && d.y > -8f)
                        {
                            state = State.Chase;
                            timer = chaseTime;
                            visual.Play(fly);
                        }
                    }
                    break;
                case State.Chase:
                {
                    timer -= dt;
                    Vector3 target = p != null ? p.position + Vector3.up * 0.9f : roost;
                    Vector3 dir = (target - transform.position).normalized;
                    Vector3 wobble = new Vector3(0f, Mathf.Sin(Time.time * 9f) * 1.6f, 0f);
                    transform.position += (dir * speed + wobble) * dt;
                    Face(dir.x >= 0f ? 1 : -1);
                    if (timer <= 0f) state = State.Return;
                    break;
                }
                case State.Return:
                    transform.position = Vector3.MoveTowards(transform.position, roost, speed * 1.2f * dt);
                    Face(roost.x >= transform.position.x ? 1 : -1);
                    if ((transform.position - roost).sqrMagnitude < 0.01f)
                    {
                        transform.position = roost;
                        state = State.Hang;
                        rest = 3f;
                        visual.Play(hang);
                    }
                    break;
            }
        }
    }
}
