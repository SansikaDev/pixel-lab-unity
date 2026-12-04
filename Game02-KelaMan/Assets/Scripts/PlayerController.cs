using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(10)]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6.4f;
    public float jumpVelocity = 13.2f;
    public float gravityScale = 3.3f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;
    public float maxFall = 17f;

    public float Facing { get; private set; } = 1f;
    public float invulnerable;

    Rigidbody2D body;
    SpriteRenderer sprite;
    BoxCollider2D box;
    ContactFilter2D groundFilter;
    readonly Collider2D[] groundHits = new Collider2D[2];

    float coyote;
    float jumpBuffer;
    bool jumpHeld;
    bool grounded;
    bool locked;
    MovingPlatform supportPlatform;
    float inputX;

    static readonly Sprite[] RunFrames = new Sprite[4];

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();

        body.gravityScale = gravityScale;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.sharedMaterial = SpriteBank.Slippery;

        groundFilter = new ContactFilter2D();
        groundFilter.useLayerMask = true;
        groundFilter.useTriggers = false;
        groundFilter.SetLayerMask(LayerMask.GetMask("Default"));

        RunFrames[0] = SpriteBank.PlayerRun1;
        RunFrames[1] = SpriteBank.PlayerRun2;
        RunFrames[2] = SpriteBank.PlayerRun3;
        RunFrames[3] = SpriteBank.PlayerRun4;
        sprite.sprite = SpriteBank.PlayerIdle;
    }

    void Update()
    {
        if (invulnerable > 0f)
        {
            invulnerable -= Time.deltaTime;
            float blink = Mathf.PingPong(Time.time * 18f, 1f);
            sprite.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.35f, 1f, blink));
        }
        else
        {
            sprite.color = Color.white;
        }

        if (locked || PlatformerGame.I == null || !PlatformerGame.I.playing)
            return;

        ReadInput();
        if (transform.position.y < -6.5f)
            PlatformerGame.I.Respawn();
    }

    void FixedUpdate()
    {
        if (locked)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        grounded = CheckGround();
        if (!grounded)
            supportPlatform = null;
        if (grounded)
            coyote = coyoteTime;
        else
            coyote -= Time.fixedDeltaTime;

        float accel = grounded ? 80f : 46f;
        Vector2 platformVelocity = supportPlatform != null ? supportPlatform.Velocity : Vector2.zero;
        float vx = Mathf.MoveTowards(body.linearVelocity.x, inputX * moveSpeed + platformVelocity.x, accel * Time.fixedDeltaTime);
        float vy = body.linearVelocity.y;

        if (grounded && platformVelocity.y > 0f)
            vy = Mathf.Max(vy, platformVelocity.y);

        if (jumpBuffer > 0f && coyote > 0f)
        {
            vy = jumpVelocity;
            jumpBuffer = 0f;
            coyote = 0f;
            grounded = false;
            vy += platformVelocity.y;
            supportPlatform = null;
            PlatformerGame.I.PlayJump();
        }
        else if (!jumpHeld && vy > 0f)
        {
            vy -= 24f * Time.fixedDeltaTime;
        }

        if (vy < -maxFall)
            vy = -maxFall;

        body.linearVelocity = new Vector2(vx, vy);
        Animate(vx);
    }

    public void Lock()
    {
        locked = true;
        inputX = 0f;
        supportPlatform = null;
        body.linearVelocity = Vector2.zero;
        body.gravityScale = 0f;
        body.bodyType = RigidbodyType2D.Kinematic;
        sprite.sprite = SpriteBank.PlayerIdle;
        sprite.color = Color.white;
    }

    void ReadInput()
    {
        inputX = 0f;
        bool jumpPressed = false;
        jumpHeld = false;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                inputX -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                inputX += 1f;
            jumpPressed = keyboard.spaceKey.wasPressedThisFrame
                || keyboard.wKey.wasPressedThisFrame
                || keyboard.upArrowKey.wasPressedThisFrame;
            jumpHeld = keyboard.spaceKey.isPressed || keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
        }

        Gamepad pad = Gamepad.current;
        if (pad != null)
        {
            inputX += pad.leftStick.x.ReadValue();
            if (pad.dpad.left.isPressed)
                inputX -= 1f;
            if (pad.dpad.right.isPressed)
                inputX += 1f;
            jumpPressed |= pad.buttonSouth.wasPressedThisFrame;
            jumpHeld |= pad.buttonSouth.isPressed;
        }

        inputX = Mathf.Clamp(inputX, -1f, 1f);
        if (Mathf.Abs(inputX) > 0.05f)
            Facing = Mathf.Sign(inputX);

        if (jumpPressed)
            jumpBuffer = jumpBufferTime;
        else
            jumpBuffer -= Time.deltaTime;
    }

    bool CheckGround()
    {
        Bounds bounds = box.bounds;
        Vector2 size = new Vector2(bounds.size.x * 0.72f, 0.1f);
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y);
        int hits = Physics2D.OverlapBox(origin, size, 0f, groundFilter, groundHits);
        return hits > 0;
    }

    void Animate(float vx)
    {
        if (!grounded)
            sprite.sprite = SpriteBank.PlayerJump;
        else if (Mathf.Abs(vx) > 0.2f)
            sprite.sprite = RunFrames[Mathf.FloorToInt(Time.time * 11f) % RunFrames.Length];
        else
            sprite.sprite = SpriteBank.PlayerIdle;

        if (Mathf.Abs(inputX) > 0.05f)
            sprite.flipX = Facing < 0f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryRide(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        TryRide(collision);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (supportPlatform != null && collision.collider == supportPlatform.GetComponent<Collider2D>())
            supportPlatform = null;
    }

    void TryRide(Collision2D collision)
    {
        if (locked || body.linearVelocity.y > 0.15f)
            return;

        MovingPlatform platform = collision.collider.GetComponent<MovingPlatform>();
        if (platform == null)
            return;

        int count = collision.contactCount;
        for (int i = 0; i < count; i++)
        {
            if (collision.GetContact(i).normal.y > 0.45f)
            {
                supportPlatform = platform;
                return;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlatformerGame game = PlatformerGame.I;
        if (game == null || !game.playing)
            return;

        if (other.GetComponent<GoalZone>() != null)
            game.Win();
        else if (invulnerable <= 0f && other.GetComponent<Hazard>() != null)
            game.Respawn();
        else if (other.GetComponent<Checkpoint>() is Checkpoint checkpoint)
            game.Claim(checkpoint);
    }
}
