using UnityEngine;

// The explorer. WASD / stick moves, and Space / A jumps. Mud patches slow movement.
public class PlayerSurvival : MonoBehaviour
{
    public float speed = 6.5f;
    public float jumpSpeed = 7f;
    public int maxHp = 5;
    public float mudSpeedFactor = 0.55f;
    public float invincibleSeconds = 0.55f;

    public int Hp { get; private set; }

    CharacterController controller;
    Bouncy bouncy;
    Renderer[] parts;
    float verticalVelocity;
    float invincibleUntil;
    bool wasGrounded = true;
    float airTime;
    int mudDepth;

    void Awake()
    {
        Hp = maxHp;
        controller = GetComponent<CharacterController>();
        Transform model = transform.Find("Model");
        if (model != null)
        {
            bouncy = model.GetComponent<Bouncy>();
            parts = model.GetComponentsInChildren<Renderer>();
        }
    }

    public void EnterMud()
    {
        mudDepth++;
    }

    public void ExitMud()
    {
        mudDepth = Mathf.Max(0, mudDepth - 1);
    }

    void Update()
    {
        Blink();
        if (controller == null)
            return;

        bool playing = GameDirector.IsPlaying;
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        if (Camera.main != null)
        {
            forward = Camera.main.transform.forward;
            right = Camera.main.transform.right;
            forward.y = 0f;
            right.y = 0f;
            if (forward.sqrMagnitude > 0.001f)
                forward.Normalize();
            if (right.sqrMagnitude > 0.001f)
                right.Normalize();
        }

        Vector2 moveInput = playing ? GameControls.Move() : Vector2.zero;
        Vector3 wish = right * moveInput.x + forward * moveInput.y;
        if (wish.sqrMagnitude > 1f)
            wish.Normalize();

        if (wish.sqrMagnitude > 0.0001f)
        {
            Quaternion facing = Quaternion.LookRotation(wish, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, 720f * Time.deltaTime);
        }

        bool grounded = controller.isGrounded;
        if (!grounded)
            airTime += Time.deltaTime;
        if (grounded && !wasGrounded && airTime > 0.15f)
        {
            if (bouncy != null)
                bouncy.Squish(0.3f);
            SoundFx.Play(SoundFx.Sound.Land, 0.35f);
        }
        if (grounded)
            airTime = 0f;
        wasGrounded = grounded;

        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (playing && GameControls.JumpPressed() && grounded)
        {
            verticalVelocity = jumpSpeed;
            if (bouncy != null)
                bouncy.Squish(-0.3f);
            SoundFx.Play(SoundFx.Sound.Jump, 0.4f, Random.Range(0.95f, 1.05f));
        }

        verticalVelocity += Physics.gravity.y * 1.7f * Time.deltaTime;

        float moveSpeed = speed * (mudDepth > 0 ? mudSpeedFactor : 1f);
        Vector3 velocity = wish * moveSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (bouncy != null)
            bouncy.airborne = !controller.isGrounded;
    }

    public void Damage(int amount)
    {
        if (!GameDirector.IsPlaying || Time.time < invincibleUntil || Hp <= 0)
            return;

        Hp -= amount;
        invincibleUntil = Time.time + invincibleSeconds;
        CameraFollow.Shake(0.35f);
        SoundFx.Play(SoundFx.Sound.Hit, 0.6f);
        if (bouncy != null)
            bouncy.Squish(0.4f);

        if (Hp <= 0)
        {
            Hp = 0;
            GameDirector.Instance.GameOver();
        }
    }

    void Blink()
    {
        if (parts == null)
            return;

        bool visible = Time.time >= invincibleUntil || Mathf.Repeat(Time.time * 12f, 1f) < 0.5f;
        if (Hp <= 0)
            visible = true;
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] != null)
                parts[i].enabled = visible;
        }
    }
}
