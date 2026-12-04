using System.Collections;
using UnityEngine;

/// <summary>
/// Draws the explorer and moves it smoothly after the grid has already updated.
/// The root turns with the heading and carries the pointer; the body and shadow stay upright
/// and bounce while walking. A blocked Forward plays a short forward-and-back bump.
/// </summary>
public sealed class RobotView : MonoBehaviour
{
    const float BodyScale = 0.82f;

    Vector3 target;
    float targetAngle;
    float moveSpeed = 4f;
    float turnSpeed = 360f;
    bool bumping;
    float walkPhase;
    float hop;
    Transform body;
    SpriteRenderer bodySprite;
    Transform shadow;

    void Awake()
    {
        GameObject shadowObject = new GameObject("Shadow");
        shadow = shadowObject.transform;
        shadow.SetParent(transform, false);
        SpriteRenderer shadowSprite = shadowObject.AddComponent<SpriteRenderer>();
        shadowSprite.sprite = SpriteFactory.Circle;
        shadowSprite.color = new Color(0f, 0f, 0f, 0.18f);
        shadowSprite.sortingOrder = 99;

        GameObject bodyObject = new GameObject("Body");
        body = bodyObject.transform;
        body.SetParent(transform, false);
        bodySprite = bodyObject.AddComponent<SpriteRenderer>();
        bodySprite.sprite = SpriteFactory.Creature;
        bodySprite.sortingOrder = 100;

        GameObject pointerObject = new GameObject("Pointer");
        pointerObject.transform.SetParent(transform, false);
        pointerObject.transform.localPosition = new Vector3(0f, 0.5f * GameConfig.CellSize, 0f);
        pointerObject.transform.localScale = Vector3.one * (0.26f * GameConfig.CellSize);
        SpriteRenderer pointer = pointerObject.AddComponent<SpriteRenderer>();
        pointer.sprite = SpriteFactory.Pointer;
        pointer.sortingOrder = 101;
    }

    void Update()
    {
        if (bumping)
            return;

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, turnSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void LateUpdate()
    {
        bool walking = bumping || (transform.position - target).sqrMagnitude > 0.0001f;
        if (walking)
            walkPhase += Time.deltaTime * 14f;
        else
            walkPhase = 0f;

        float bounce = walking ? Mathf.Abs(Mathf.Sin(walkPhase)) * 0.09f : 0f;
        float breathe = Mathf.Sin(Time.time * 2.2f) * 0.025f;
        float lift = (bounce + hop) * GameConfig.CellSize;

        body.position = transform.position + Vector3.up * lift;
        body.rotation = Quaternion.identity;
        body.localScale = new Vector3(1f + breathe, 1f - breathe, 1f) * (BodyScale * GameConfig.CellSize);
        Vector3 heading = Quaternion.Euler(0f, 0f, targetAngle) * Vector3.up;
        bodySprite.flipX = heading.x < -0.5f;

        float shadowSize = BodyScale * GameConfig.CellSize * (1f - Mathf.Min(0.5f, lift));
        shadow.position = transform.position + Vector3.down * (0.32f * GameConfig.CellSize);
        shadow.rotation = Quaternion.identity;
        shadow.localScale = new Vector3(shadowSize * 0.7f, shadowSize * 0.2f, 1f);
    }

    public void Snap(Vector3 position, float angle)
    {
        StopAllCoroutines();
        bumping = false;
        hop = 0f;
        target = position;
        targetAngle = angle;
        transform.position = position;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void SyncTarget(Vector3 position, float angle)
    {
        target = position;
        targetAngle = angle;
    }

    /// <summary>Three happy hops with sparkles at the goal.</summary>
    public void Celebrate()
    {
        StartCoroutine(CelebrateRoutine());
    }

    IEnumerator CelebrateRoutine()
    {
        Sparkles.Burst(transform.position + Vector3.up * 0.3f, GameConfig.StarOn, 16);
        for (int i = 0; i < 3; i++)
        {
            float time = 0f;
            while (time < 0.3f)
            {
                time += Time.deltaTime;
                hop = Mathf.Sin(Mathf.Clamp01(time / 0.3f) * Mathf.PI) * 0.3f;
                yield return null;
            }
            hop = 0f;
        }
    }

    public IEnumerator Present(StepResult result, float duration)
    {
        duration = Mathf.Max(0.05f, duration);
        moveSpeed = GameConfig.CellSize / duration;
        turnSpeed = 360f / duration;

        if (result.kind == StepKind.Done)
            yield break;

        if (result.kind == StepKind.Bump)
        {
            yield return StartCoroutine(Bump(duration));
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (!bumping)
        {
            transform.position = target;
            transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
        }
    }

    IEnumerator Bump(float duration)
    {
        bumping = true;
        Vector3 origin = transform.position;
        Vector3 poke = origin + (Vector3)(transform.up * (GameConfig.CellSize * 0.22f));
        float half = duration * 0.5f;
        float time = 0f;
        while (time < half)
        {
            time += Time.deltaTime;
            transform.position = Vector3.Lerp(origin, poke, Mathf.Clamp01(time / half));
            yield return null;
        }

        time = 0f;
        while (time < half)
        {
            time += Time.deltaTime;
            transform.position = Vector3.Lerp(poke, origin, Mathf.Clamp01(time / half));
            yield return null;
        }

        transform.position = origin;
        bumping = false;
    }
}
