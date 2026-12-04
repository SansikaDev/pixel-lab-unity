using System.Collections;
using BugSquash.Core;
using UnityEngine;

namespace BugSquash
{
    /// <summary>
    /// Performs boss attacks as coroutines: a warning-ring telegraph, then the move itself.
    /// Reports <see cref="IsBusy"/> while attacking and <see cref="IsInvulnerable"/> while phased out.
    /// </summary>
    public sealed class BossAttackExecutor : MonoBehaviour
    {
        private BossDefinition definition;
        private Transform target;
        private Arena arena;
        private EntityFactory factory;
        private EnemySpawner spawner;
        private Transform warningRing;
        private SpriteRenderer[] renderers;

        /// <summary>True while an attack is running.</summary>
        public bool IsBusy { get; private set; }

        /// <summary>True while the boss is phased out (teleporting).</summary>
        public bool IsInvulnerable { get; private set; }

        /// <summary>Injects dependencies. Call after the boss visuals (and inactive warning ring) exist.</summary>
        public void Initialize(BossDefinition stats, Transform chaseTarget, Arena playArena, EntityFactory entityFactory,
            EnemySpawner enemySpawner, Transform warning)
        {
            definition = stats;
            target = chaseTarget;
            arena = playArena;
            factory = entityFactory;
            spawner = enemySpawner;
            warningRing = warning;
            renderers = GetComponentsInChildren<SpriteRenderer>();
        }

        /// <summary>Starts an attack unless one is already running.</summary>
        public void Execute(BossAttackType attack)
        {
            if (!IsBusy) StartCoroutine(Run(attack));
        }

        /// <summary>Cancels any running attack and restores the boss's normal look.</summary>
        public void StopAll()
        {
            StopAllCoroutines();
            IsBusy = false;
            IsInvulnerable = false;
            SetAlpha(1f);
            if (warningRing != null) warningRing.gameObject.SetActive(false);
        }

        private IEnumerator Run(BossAttackType attack)
        {
            IsBusy = true;
            yield return Telegraph();

            switch (attack)
            {
                case BossAttackType.Charge: yield return Charge(); break;
                case BossAttackType.RadialBurst: RadialBurst(); break;
                case BossAttackType.AimedVolley: yield return AimedVolley(); break;
                case BossAttackType.Teleport: yield return Teleport(); break;
                case BossAttackType.Summon: Summon(); break;
            }

            yield return new WaitForSeconds(GameConstants.Boss.RecoverSeconds);
            IsBusy = false;
        }

        private IEnumerator Telegraph()
        {
            warningRing.gameObject.SetActive(true);
            GameFeedback.Play(SoundId.BossTelegraph);
            float duration = GameConstants.Boss.TelegraphSeconds;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                float scale = Mathf.Lerp(1f, GameConstants.Boss.WarningRingScale, elapsed / duration);
                warningRing.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            warningRing.gameObject.SetActive(false);
        }

        private IEnumerator Charge()
        {
            Vector2 direction = DirectionToTarget();
            float speed = definition.Speed * GameConstants.Boss.ChargeSpeedMultiplier;
            GameFeedback.Play(SoundId.BossCharge, RumblePresets.BossCharge);
            for (float elapsed = 0f; elapsed < GameConstants.Boss.ChargeSeconds; elapsed += Time.deltaTime)
            {
                Vector2 next = (Vector2)transform.position + direction * (speed * Time.deltaTime);
                transform.position = arena.Clamp(next, definition.Size * 0.5f);
                yield return null;
            }
        }

        private void RadialBurst()
        {
            int count = Powered(GameConstants.Boss.RadialBurstCount);
            GameFeedback.Play(SoundId.BossBurst, RumblePresets.BossBurst);
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                factory.CreateEnemyProjectile(transform.position, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
            }
        }

        private IEnumerator AimedVolley()
        {
            int shots = Powered(GameConstants.Boss.VolleyShots);
            int bursts = Powered(GameConstants.Boss.VolleyBursts);
            for (int burst = 0; burst < bursts; burst++)
            {
                Vector2 aim = DirectionToTarget();
                GameFeedback.Play(SoundId.BossVolley);
                for (int shot = 0; shot < shots; shot++)
                {
                    float spread = (shot - (shots - 1) * 0.5f) * GameConstants.Boss.VolleySpreadDegrees;
                    factory.CreateEnemyProjectile(transform.position, Quaternion.Euler(0f, 0f, spread) * aim);
                }
                yield return new WaitForSeconds(GameConstants.Boss.VolleyBurstGapSeconds);
            }
        }

        private IEnumerator Teleport()
        {
            IsInvulnerable = true;
            GameFeedback.Play(SoundId.BossTeleport);
            yield return Fade(1f, 0f);
            transform.position = PickTeleportDestination();
            GameFeedback.Play(SoundId.BossTeleport, GameConstants.Audio.TeleportArrivePitch);
            yield return Fade(0f, 1f);
            IsInvulnerable = false;
        }

        private void Summon()
        {
            GameFeedback.Play(SoundId.BossSummon);
            int summons = Powered(GameConstants.Boss.SummonCount);
            for (int i = 0; i < summons; i++)
            {
                Vector2 offset = Random.insideUnitCircle.normalized * GameConstants.Boss.SummonRadius;
                Vector2 position = arena.Clamp((Vector2)transform.position + offset, EnemyDefinitions.Fast.Size);
                spawner.SpawnExtra(i % 2 == 0 ? EnemyType.Fast : EnemyType.Normal, position);
            }
        }

        private IEnumerator Fade(float from, float to)
        {
            float duration = GameConstants.Boss.TeleportFadeSeconds;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                SetAlpha(Mathf.Lerp(from, to, elapsed / duration));
                yield return null;
            }
            SetAlpha(to);
        }

        private Vector2 PickTeleportDestination()
        {
            float inset = definition.Size;
            Vector2 candidate = arena.RandomPointOnEdge(inset);
            if (target == null) return candidate;

            for (int attempt = 1; attempt < GameConstants.Enemies.SpawnPositionAttempts; attempt++)
            {
                if (Vector2.Distance(candidate, target.position) >= GameConstants.Boss.TeleportMinDistanceFromPlayer) break;
                candidate = arena.RandomPointOnEdge(inset);
            }
            return candidate;
        }

        /// <summary>Scales a per-attack count by the boss's adaptive attack power (never below one).</summary>
        private int Powered(int authoredCount)
        {
            return Mathf.Max(1, Mathf.RoundToInt(authoredCount * definition.AttackPower));
        }

        private Vector2 DirectionToTarget()
        {
            if (target == null) return Vector2.down;
            Vector2 toTarget = target.position - transform.position;
            return toTarget.sqrMagnitude > Mathf.Epsilon ? toTarget.normalized : Vector2.down;
        }

        private void SetAlpha(float alpha)
        {
            if (renderers == null) return;
            foreach (SpriteRenderer spriteRenderer in renderers)
            {
                if (spriteRenderer == null) continue;
                Color color = spriteRenderer.color;
                color.a = alpha;
                spriteRenderer.color = color;
            }
        }
    }
}
