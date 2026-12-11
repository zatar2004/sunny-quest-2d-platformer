using UnityEngine;

namespace Sunny.Enemies
{
    /// <summary>Hovers on a gentle figure-eight and swoops at the player when they pass underneath (eagle).</summary>
    public sealed class Flyer : Enemy
    {
        [SerializeField] float hoverRadius = 2.5f;
        [SerializeField] float hoverSpeed = 1.2f;
        [SerializeField] float detectRange = 6f;
        [SerializeField] float swoopSpeed = 10f;
        [SerializeField] float returnSpeed = 4f;
        [SerializeField] float cooldown = 2.5f;

        enum State { Hover, Windup, Swoop, Return }
        State state;
        Vector3 home;
        Vector3 target;
        float t;
        float timer;
        float cooldownTimer;

        void Start() => home = transform.position;

        void Update()
        {
            float dt = Time.deltaTime;
            t += dt;
            cooldownTimer -= dt;
            var p = Player;
            switch (state)
            {
                case State.Hover:
                {
                    var pos = home + new Vector3(Mathf.Sin(t * hoverSpeed) * hoverRadius, Mathf.Sin(t * hoverSpeed * 2f) * 0.5f, 0f);
                    Face(Mathf.Cos(t * hoverSpeed) >= 0f ? 1 : -1);
                    transform.position = pos;
                    if (p != null && cooldownTimer <= 0f)
                    {
                        Vector2 d = p.position - transform.position;
                        if (Mathf.Abs(d.x) < detectRange && d.y < -0.5f && d.y > -8f)
                        {
                            state = State.Windup;
                            timer = 0.35f;
                            target = p.position + Vector3.up * 0.8f;
                            Face(d.x >= 0f ? 1 : -1);
                        }
                    }
                    break;
                }
                case State.Windup:
                    timer -= dt;
                    transform.position += Vector3.up * (dt * 2f);
                    if (timer <= 0f) { state = State.Swoop; timer = 1.2f; }
                    break;
                case State.Swoop:
                    timer -= dt;
                    transform.position = Vector3.MoveTowards(transform.position, target, swoopSpeed * dt);
                    if (timer <= 0f || (transform.position - target).sqrMagnitude < 0.05f) state = State.Return;
                    break;
                case State.Return:
                {
                    var back = home + new Vector3(Mathf.Sin(t * hoverSpeed) * hoverRadius, 0f, 0f);
                    Face(back.x >= transform.position.x ? 1 : -1);
                    transform.position = Vector3.MoveTowards(transform.position, back, returnSpeed * dt);
                    if ((transform.position - back).sqrMagnitude < 0.04f) { state = State.Hover; cooldownTimer = cooldown; }
                    break;
                }
            }
        }
    }
}
