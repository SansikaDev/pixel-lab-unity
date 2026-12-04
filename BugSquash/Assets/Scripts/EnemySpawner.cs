using System;
using System.Collections.Generic;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Spawns a wave's enemies one at a time at the arena edge (away from the player),
    /// spawns extra minions on request (boss summons) and reports kills.
    /// Knows nothing about scoring or wave progression.
    /// </summary>
    public sealed class EnemySpawner : MonoBehaviour
    {
        private const float SummonSpeedMultiplier = 1f;

        private readonly Queue<EnemyType> pending = new Queue<EnemyType>();
        private readonly List<Enemy> alive = new List<Enemy>();

        private EntityFactory factory;
        private Arena arena;
        private Transform target;
        private float speedMultiplier;
        private float spawnInterval;
        private float timer;

        /// <summary>Raised when any spawned enemy is killed.</summary>
        public event Action<Enemy> EnemyKilled;

        /// <summary>Enemies still waiting to be spawned in the current wave.</summary>
        public int PendingCount => pending.Count;

        /// <summary>Spawned enemies that are still alive.</summary>
        public int AliveCount => alive.Count;

        /// <summary>Sets the factory, arena and chase target for the current level.</summary>
        public void Configure(EntityFactory entityFactory, Arena playArena, Transform chaseTarget)
        {
            Clear();
            factory = entityFactory;
            arena = playArena;
            target = chaseTarget;
        }

        /// <summary>Queues all enemies of <paramref name="wave"/> in random order and starts spawning.</summary>
        public void BeginWave(WaveConfig wave)
        {
            if (wave == null) throw new ArgumentNullException(nameof(wave));

            speedMultiplier = wave.SpeedMultiplier;
            spawnInterval = wave.SpawnInterval;
            timer = 0f;

            pending.Clear();
            List<EnemyType> order = wave.CreateSpawnList();
            Shuffle(order);
            foreach (EnemyType type in order) pending.Enqueue(type);
        }

        /// <summary>Spawns one extra enemy immediately at <paramref name="position"/>.</summary>
        public void SpawnExtra(EnemyType type, Vector2 position)
        {
            if (factory != null) Track(factory.CreateEnemy(EnemyDefinitions.Get(type), SummonSpeedMultiplier, position, target));
        }

        /// <summary>Stops spawning and pops every living enemy without counting kills.</summary>
        public void DismissAll()
        {
            pending.Clear();
            foreach (Enemy enemy in alive.ToArray())
            {
                if (enemy == null) continue;
                enemy.Killed -= HandleKilled;
                enemy.Dismiss();
            }
            alive.Clear();
        }

        /// <summary>Stops spawning and forgets all tracked enemies (their GameObjects are owned by the level root).</summary>
        public void Clear()
        {
            pending.Clear();
            foreach (Enemy enemy in alive)
            {
                if (enemy != null) enemy.Killed -= HandleKilled;
            }
            alive.Clear();
        }

        private void Update()
        {
            if (pending.Count == 0 || factory == null) return;

            timer -= Time.deltaTime;
            if (timer > 0f) return;

            EnemyType type = pending.Dequeue();
            Track(factory.CreateEnemy(EnemyDefinitions.Get(type), speedMultiplier, PickSpawnPosition(), target));
            timer = spawnInterval;
        }

        private void Track(Enemy enemy)
        {
            enemy.Killed += HandleKilled;
            alive.Add(enemy);
        }

        private Vector2 PickSpawnPosition()
        {
            float inset = GameConstants.Enemies.SpawnEdgeInset;
            float minDistance = GameConstants.Enemies.MinSpawnDistanceFromPlayer;
            Vector2 candidate = arena.RandomPointOnEdge(inset);
            if (target == null) return candidate;

            for (int attempt = 1; attempt < GameConstants.Enemies.SpawnPositionAttempts; attempt++)
            {
                if (Vector2.Distance(candidate, target.position) >= minDistance) return candidate;
                candidate = arena.RandomPointOnEdge(inset);
            }
            return candidate;
        }

        private void HandleKilled(Enemy enemy)
        {
            enemy.Killed -= HandleKilled;
            alive.Remove(enemy);
            EnemyKilled?.Invoke(enemy);
        }

        private static void Shuffle(List<EnemyType> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
