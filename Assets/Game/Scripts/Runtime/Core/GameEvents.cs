using System;
using UnityEngine;

namespace Sunny.Core
{
    public enum GameEvent
    {
        Jump, Land, Dash, Stomp, EnemyKilled, PlayerHurt, PlayerDied, Respawned,
        Gem, Cherry, Star, PowerUp, Fireball, FireballHit, EnemyShot, CrateBroken,
        Checkpoint, LevelComplete, Pause, Unpause, UiMove, UiSelect, UiBack, GemTally, HeartRestored,
    }

    /// <summary>One hub for gameplay moments; audio, FX and UI listen here instead of being wired by hand.</summary>
    public static class GameEvents
    {
        public static event Action<GameEvent, Vector3> Raised;
        public static void Raise(GameEvent e, Vector3 at = default) => Raised?.Invoke(e, at);
    }
}
