using System;
using System.Collections;
using Sunny.Combat;
using Sunny.FX;
using Sunny.Items;
using Sunny.Level;
using Sunny.Player;
using UnityEngine;

namespace Sunny.Core
{
    /// <summary>Runs one level: pickups, checkpoints, death and respawn, finishing and saving the result.</summary>
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] LevelInfo info;
        [SerializeField] float respawnDelay = 1.2f;

        PlayerHealth health;
        PlayerCombat combat;
        Vector3 respawnPoint;
        bool respawning;

        public static GameSession Instance { get; private set; }
        public LevelStats Stats { get; private set; }
        public LevelInfo Info => info;
        public PlayerController Player { get; private set; }
        public PlayerHealth Health => health;
        public PlayerCombat Combat => combat;
        public ProgressStore Progress { get; private set; }
        public bool IsFinished { get; private set; }
        public float ElapsedTime { get; private set; }
        public int Deaths { get; private set; }

        public event Action StatsChanged;
        public event Action RespawnStarted;
        public event Action Respawned;
        public event Action LevelCompleted;

        void Awake()
        {
            Instance = this;
            if (info == null) info = FindAnyObjectByType<LevelInfo>();
            Stats = new LevelStats(info != null ? info.totalGems : 0);
            Progress = new ProgressStore(new PlayerPrefsStore());
            var go = GameObject.FindWithTag("Player");
            if (go != null)
            {
                Player = go.GetComponent<PlayerController>();
                health = go.GetComponent<PlayerHealth>();
                combat = go.GetComponent<PlayerCombat>();
            }
        }

        void Start()
        {
            if (Player == null) return;
            respawnPoint = Player.transform.position;
            health.Died += OnDied;
        }

        void OnDestroy()
        {
            if (health != null) health.Died -= OnDied;
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (!IsFinished) ElapsedTime += Time.deltaTime;
        }

        public void CollectGem(int id, Vector3 at)
        {
            if (!Stats.CollectGem(id)) return;
            GameEvents.Raise(GameEvent.Gem, at);
            StatsChanged?.Invoke();
        }

        public void CollectStar(int index, Vector3 at)
        {
            if (Stats.HasStar(index)) return;
            Stats.CollectStar(index);
            GameEvents.Raise(GameEvent.Star, at);
            StatsChanged?.Invoke();
        }

        public void CollectCherry(Vector3 at)
        {
            bool healed = health != null && health.Health.Heal(1);
            GameEvents.Raise(GameEvent.Cherry, at);
            if (healed) GameEvents.Raise(GameEvent.HeartRestored, at);
            StatsChanged?.Invoke();
        }

        public void CollectFire(Vector3 at)
        {
            combat?.GiveFire();
            GameEvents.Raise(GameEvent.PowerUp, at);
            StatsChanged?.Invoke();
        }

        public void SetCheckpoint(Vector3 position)
        {
            respawnPoint = position;
            GameEvents.Raise(GameEvent.Checkpoint, position);
        }

        void OnDied()
        {
            if (!respawning && !IsFinished) StartCoroutine(Respawn());
        }

        IEnumerator Respawn()
        {
            respawning = true;
            Deaths++;
            RespawnStarted?.Invoke();
            var iris = UI.ScreenTransition.Instance;
            yield return new WaitForSeconds(respawnDelay * 0.5f);
            if (iris != null) yield return iris.Close(null, 0.4f);
            else yield return new WaitForSeconds(respawnDelay * 0.5f);
            combat?.ClearFire();
            Player.Teleport(respawnPoint);
            health.Revive();
            if (CameraRig.Main != null) CameraRig.Main.Snap();
            GameEvents.Raise(GameEvent.Respawned, respawnPoint);
            Respawned?.Invoke();
            respawning = false;
            if (iris != null) yield return iris.Open(null, 0.45f);
        }

        public void CompleteLevel()
        {
            if (IsFinished) return;
            IsFinished = true;
            health.Health.Locked = true;
            Player.Celebrate();
            if (info != null) Progress.Submit(info.levelId, Stats.Trophy, Stats.StarMask, Stats.Gems);
            GameEvents.Raise(GameEvent.LevelComplete, Player.transform.position);
            LevelCompleted?.Invoke();
        }
    }
}
