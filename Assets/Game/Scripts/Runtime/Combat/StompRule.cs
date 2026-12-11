using System.Collections.Generic;
using UnityEngine;

namespace Sunny.Combat
{
    public enum ContactResult { None, Stomp, KillNoBounce, Kill, Hurt }

    public static class StompRule
    {
        public const float Tolerance = 0.25f;

        /// <summary>A stomp is the player moving down (or level) with their feet at or above the enemy's top.</summary>
        public static bool IsStomp(float playerVelY, float playerBottom, float enemyTop) =>
            playerVelY < 0.1f && playerBottom >= enemyTop - Tolerance;

        /// <summary>
        /// Speed-aware stomp: a falling body can sink up to two physics steps into the enemy before the
        /// trigger reports, so the allowed depth grows with fall speed.
        /// </summary>
        public static bool IsStomp(float playerVelY, float playerBottom, float enemyTop, float dt) =>
            playerVelY < 0.1f && playerBottom >= enemyTop - (Tolerance + Mathf.Max(0f, -playerVelY) * dt * 2f);
    }

    /// <summary>What happens when the player touches an enemy. Stomp beats everything; a second enemy
    /// touched right after a stomp dies too, without a second bounce or damage.</summary>
    public static class ContactResolver
    {
        public static ContactResult Resolve(bool isStomp, bool dashing, bool recentlyStomped)
        {
            if (isStomp) return ContactResult.Stomp;
            if (recentlyStomped) return ContactResult.KillNoBounce;
            if (dashing) return ContactResult.Kill;
            return ContactResult.Hurt;
        }
    }

    /// <summary>
    /// Resolves every enemy and hazard touch from one physics step together, so the result never
    /// depends on callback order: any stomp wins (one bounce, no damage), otherwise a dash kills
    /// enemies, otherwise the player takes one hit.
    /// </summary>
    public static class ContactBatch
    {
        public struct Contact
        {
            public bool isEnemy;
            public bool isStomp;
            public bool stompable;
        }

        public sealed class Result
        {
            public bool bounce;
            public bool damage;
            public readonly List<int> kills = new List<int>();
        }

        public static Result Resolve(List<Contact> contacts, bool dashing, bool inStompGrace)
        {
            var r = new Result();
            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (c.isEnemy && c.isStomp && c.stompable) r.kills.Add(i);
            }
            if (r.kills.Count > 0) { r.bounce = true; return r; }
            if (inStompGrace) return r;
            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (c.isEnemy && dashing) r.kills.Add(i);
                else r.damage = true;
            }
            return r;
        }
    }
}
