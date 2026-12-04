using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// One side-view fighter. The match calls Tick, then polls both fighters for hits
/// so a same-frame trade lands for both players.
/// </summary>
public class Fighter : MonoBehaviour
{
    public enum AttackHeight { High, Mid, Low }
    public enum Limb { Arm, Leg }

    public struct AttackDef
    {
        public float startup, active, recovery;
        public float damage, hitstun, blockstun, push, launch, lunge;
        public bool knockdown;
        public AttackHeight height;
        public Limb limb;
        public float swing;
        public Vector3 hitOffset;
        public Vector3 hitSize;
    }

    public struct HitConnect
    {
        public bool blocked;
        public Vector3 point;
    }

    public struct Style
    {
        public string name;
        public Color torso, legs, skin, hair, boots, gloves;
        public bool mask;
    }

    struct Stick
    {
        public float x, z;
        public bool crouch, jump, lp, hp, lk, hk, pressed;
    }

    enum State { Neutral, Attack, Hitstun, Blockstun, Knockdown, Getup, Win }

    public Fighter Opponent;
    public int PlayerIndex;
    public bool AutoFight;

    public string Name => style.name;
    public float Health { get; private set; }
    public float MaxHealth => 100f;
    public int Rounds;
    public bool FacingRight { get; private set; } = true;
    public int ShownCombo { get; private set; }
    public float HurtFlash { get; private set; }
    public bool StrikeIncoming => state == State.Attack && stateTime < current.startup + current.active * 0.4f;
    public AttackHeight IncomingHeight => current.height;

    Style style;
    State state;
    AttackId attackId;
    AttackDef current;
    float stateTime;
    float hitstunDuration;
    float blockstunDuration;
    Vector3 velocity;
    bool grounded = true;
    bool hitConnected;
    bool pendingKnockdown;
    bool jumpAttackUsed;
    int airHits;
    float crouchBlend;
    float dashTime;
    int dashDir;
    float lastTapTime;
    int lastTapDir;
    int prevDir;
    AttackId buffer = AttackId.None;
    float bufferUntil;
    float comboClear;
    float aiTimer;
    Stick input;

    Transform facingPivot;
    Transform visual;
    Transform hip;
    Transform armNear, armFar, thighNear, thighFar, shinNear, shinFar;

    const float WalkSpeed = 4.1f;
    const float BackSpeed = 3.05f;
    const float SideSpeed = 3.4f;
    const float JumpSpeed = 7.6f;
    const float Gravity = 22f;

    public void Init(int playerIndex, Style fighterStyle)
    {
        PlayerIndex = playerIndex;
        style = fighterStyle;
        Health = MaxHealth;
        BuildBody();
    }

    public void ResetFighter(Vector3 position, bool faceRight)
    {
        transform.position = position;
        FacingRight = faceRight;
        Health = MaxHealth;
        state = State.Neutral;
        stateTime = 0f;
        velocity = Vector3.zero;
        grounded = true;
        hitConnected = false;
        pendingKnockdown = false;
        jumpAttackUsed = false;
        airHits = 0;
        crouchBlend = 0f;
        dashTime = 0f;
        buffer = AttackId.None;
        ShownCombo = 0;
        comboClear = 0f;
        HurtFlash = 0f;
        prevDir = 0;
    }

    public void Tick(float dt, bool locked)
    {
        if (HurtFlash > 0f)
            HurtFlash = Mathf.Max(0f, HurtFlash - Time.deltaTime);

        if (!locked && dt > 0f)
        {
            Stick human = ReadHuman();
            if (PlayerIndex == 1 && human.pressed)
                AutoFight = false;
            input = PlayerIndex == 1 && AutoFight ? Think(dt) : human;
            AttackId chosen = ChooseAttack();
            if (chosen != AttackId.None)
            {
                buffer = chosen;
                bufferUntil = Time.time + 0.16f;
            }
        }
        else
        {
            input = default;
        }

        stateTime += dt;
        AdvanceState();
        if (state == State.Neutral && buffer != AttackId.None && Time.time <= bufferUntil)
            StartAttack(buffer);

        UpdateFacing();
        Move(dt, locked);
        Animate(dt);
    }

    public bool PollHit(Fighter other, out HitConnect hit)
    {
        hit = default;
        if (other == null || state != State.Attack || hitConnected || !ActiveNow())
            return false;
        if (!other.CanBeHit())
            return false;

        Bounds mine = HitBounds();
        Bounds theirs = other.HurtBounds();
        if (!mine.Intersects(theirs))
            return false;
        if (current.height == AttackHeight.High && other.IsDucking())
            return false;

        hit.blocked = other.IsBlocking(current.height);
        hit.point = Vector3.Lerp(mine.center, theirs.center, 0.5f);
        return true;
    }

    public void CommitHit(Fighter other, HitConnect hit)
    {
        hitConnected = true;
        if (hit.blocked)
            other.TakeBlock(this, current);
        else
            other.TakeHit(this, current);
    }

    public void ForceDown()
    {
        velocity.x = 0f;
        EnterKnockdown();
    }

    public void ForceWin()
    {
        if (state == State.Knockdown || Health <= 0f)
            return;
        state = State.Win;
        stateTime = 0f;
        velocity = Vector3.zero;
    }

    void TakeHit(Fighter attacker, AttackDef atk)
    {
        Health = Mathf.Max(0f, Health - atk.damage);
        HurtFlash = 0.12f;
        ShownCombo++;
        comboClear = 0.85f;
        if (!grounded)
            airHits++;

        float away = Mathf.Sign(transform.position.x - attacker.transform.position.x);
        if (Mathf.Abs(away) < 0.01f)
            away = attacker.FacingRight ? 1f : -1f;
        velocity.x = away * atk.push;
        if (Mathf.Abs(transform.position.x) > FightRules.ArenaX - 0.45f && Mathf.Sign(transform.position.x) == away)
            atk.hitstun += 0.1f;

        bool launches = atk.launch > 1f;
        pendingKnockdown = atk.knockdown || launches || Health <= 0f;
        if (!launches && (atk.knockdown || Health <= 0f))
        {
            EnterKnockdown();
            return;
        }

        state = State.Hitstun;
        stateTime = 0f;
        hitstunDuration = atk.hitstun;
        velocity.y = atk.launch;
        grounded = velocity.y <= 0f && transform.position.y <= 0.01f;
        buffer = AttackId.None;
    }

    void TakeBlock(Fighter attacker, AttackDef atk)
    {
        state = State.Blockstun;
        stateTime = 0f;
        blockstunDuration = atk.blockstun;
        float away = Mathf.Sign(transform.position.x - attacker.transform.position.x);
        if (Mathf.Abs(away) < 0.01f)
            away = attacker.FacingRight ? 1f : -1f;
        velocity.x = away * atk.push * 0.45f;
        buffer = AttackId.None;
    }

    bool CanBeHit()
    {
        if (state == State.Knockdown || state == State.Getup || state == State.Win)
            return false;
        if (!grounded && airHits >= 1)
            return false;
        return true;
    }

    bool IsDucking()
    {
        return grounded && crouchBlend > 0.55f && state != State.Hitstun && state != State.Knockdown;
    }

    bool IsBlocking(AttackHeight height)
    {
        if (!grounded || state == State.Attack || state == State.Hitstun || state == State.Knockdown || state == State.Getup || state == State.Win)
            return false;
        if (!HoldingBack())
            return false;
        if (height == AttackHeight.Low)
            return crouchBlend > 0.5f;
        return true;
    }

    bool HoldingBack()
    {
        float back = FacingRight ? -1f : 1f;
        return input.x * back > 0.5f;
    }

    bool HoldingToward()
    {
        float toward = FacingRight ? 1f : -1f;
        return input.x * toward > 0.5f;
    }

    void AdvanceState()
    {
        switch (state)
        {
            case State.Attack:
                if (stateTime >= current.startup + current.active + current.recovery)
                    EnterNeutral();
                break;
            case State.Hitstun:
                if (!grounded)
                    break;
                if (pendingKnockdown || Health <= 0f)
                    EnterKnockdown();
                else if (stateTime >= hitstunDuration)
                    EnterNeutral();
                break;
            case State.Blockstun:
                if (stateTime >= blockstunDuration)
                    EnterNeutral();
                break;
            case State.Knockdown:
                if (Health > 0f && stateTime >= 0.82f)
                {
                    state = State.Getup;
                    stateTime = 0f;
                }
                break;
            case State.Getup:
                if (stateTime >= 0.38f)
                {
                    airHits = 0;
                    EnterNeutral();
                }
                break;
        }
    }

    void EnterNeutral()
    {
        state = State.Neutral;
        stateTime = 0f;
        pendingKnockdown = false;
    }

    void EnterKnockdown()
    {
        state = State.Knockdown;
        stateTime = 0f;
        velocity.y = 0f;
        pendingKnockdown = false;
        buffer = AttackId.None;
    }

    void StartAttack(AttackId id)
    {
        attackId = id;
        current = Define(id);
        state = State.Attack;
        stateTime = 0f;
        hitConnected = false;
        buffer = AttackId.None;
        dashTime = 0f;
        if (id == AttackId.JumpPunch || id == AttackId.JumpKick)
            jumpAttackUsed = true;
    }

    bool ActiveNow()
    {
        return stateTime >= current.startup && stateTime < current.startup + current.active;
    }

    AttackId ChooseAttack()
    {
        bool punch = input.lp || input.hp;
        bool kick = input.lk || input.hk;
        if (!punch && !kick)
            return AttackId.None;

        if (!grounded)
        {
            if (jumpAttackUsed)
                return AttackId.None;
            if (punch)
                return AttackId.JumpPunch;
            return AttackId.JumpKick;
        }

        if (input.crouch && input.hk)
            return AttackId.Sweep;
        if (input.crouch && input.lk)
            return AttackId.LowKick;
        if (input.crouch && punch)
            return AttackId.CrouchJab;
        if (HoldingToward() && input.hp)
            return AttackId.Launcher;
        if (input.lp)
            return AttackId.LightPunch;
        if (input.hp)
            return AttackId.HeavyPunch;
        if (input.lk)
            return AttackId.LightKick;
        return AttackId.HeavyKick;
    }

    void UpdateFacing()
    {
        if (Opponent == null)
            return;
        if (state != State.Neutral && state != State.Win)
            return;
        FacingRight = Opponent.transform.position.x >= transform.position.x;
    }

    void Move(float dt, bool locked)
    {
        TrackDash();

        if (state == State.Knockdown || state == State.Getup || state == State.Win)
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, 10f * dt);
            velocity.z = Mathf.MoveTowards(velocity.z, 0f, 14f * dt);
        }
        else if (locked || state == State.Hitstun || state == State.Blockstun)
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, (state == State.Neutral ? 28f : 7f) * dt);
            velocity.z = Mathf.MoveTowards(velocity.z, 0f, 16f * dt);
        }
        else if (state == State.Attack)
        {
            float dir = FacingRight ? 1f : -1f;
            if (grounded && stateTime < current.startup)
                velocity.x = dir * current.lunge;
            else
                velocity.x = Mathf.MoveTowards(velocity.x, 0f, 18f * dt);
            velocity.z = Mathf.MoveTowards(velocity.z, 0f, 16f * dt);
        }
        else if (dashTime > 0f)
        {
            velocity.x = dashDir * 12.5f;
            velocity.z = 0f;
            dashTime -= dt;
        }
        else
        {
            float toward = FacingRight ? 1f : -1f;
            float speed = Mathf.Abs(input.x) < 0.1f ? 0f : (Mathf.Sign(input.x) == toward ? WalkSpeed : BackSpeed);
            if (input.crouch)
                speed *= 0.42f;
            velocity.x = input.x * speed;
            velocity.z = input.z * SideSpeed;
            if (input.jump && grounded)
            {
                velocity.y = JumpSpeed;
                grounded = false;
            }
        }

        velocity.y -= Gravity * dt;
        Vector3 pos = transform.position + velocity * dt;
        if (pos.y <= 0f)
        {
            pos.y = 0f;
            if (velocity.y < 0f)
                velocity.y = 0f;
            if (!grounded)
            {
                grounded = true;
                jumpAttackUsed = false;
                airHits = 0;
            }
        }
        else
        {
            grounded = false;
        }

        pos.x = Mathf.Clamp(pos.x, -FightRules.ArenaX, FightRules.ArenaX);
        pos.z = Mathf.Clamp(pos.z, -FightRules.SideZ, FightRules.SideZ);
        transform.position = pos;
    }

    void TrackDash()
    {
        if (state != State.Neutral || !grounded || input.crouch)
        {
            prevDir = 0;
            return;
        }

        int dir = 0;
        if (input.x < -0.5f)
            dir = -1;
        else if (input.x > 0.5f)
            dir = 1;

        if (dir != 0 && prevDir == 0)
        {
            int toward = FacingRight ? 1 : -1;
            if (dir == toward && dir == lastTapDir && Time.time - lastTapTime < 0.26f)
            {
                dashTime = 0.15f;
                dashDir = dir;
            }
            lastTapDir = dir;
            lastTapTime = Time.time;
        }
        prevDir = dir;
    }

    void Animate(float dt)
    {
        float crouchTarget = 0f;
        if (grounded && input.crouch && (state == State.Neutral || state == State.Blockstun))
            crouchTarget = 1f;
        if (state == State.Attack && current.height == AttackHeight.Low)
            crouchTarget = 1f;
        crouchBlend = Mathf.MoveTowards(crouchBlend, crouchTarget, 8f * Mathf.Max(dt, Time.deltaTime));

        if (state == State.Neutral && grounded)
        {
            comboClear -= dt;
            if (comboClear <= 0f)
            {
                ShownCombo = 0;
            }
        }

        facingPivot.localRotation = Quaternion.Euler(0f, FacingRight ? 0f : 180f, 0f);

        bool down = state == State.Knockdown || (Health <= 0f && state != State.Win);
        float bob = down ? 0f : Mathf.Sin(Time.time * 2.2f + PlayerIndex) * 0.025f;
        visual.localRotation = Quaternion.Euler(0f, 0f, down ? 78f : 0f);
        visual.localPosition = new Vector3(0f, down ? 0.18f : bob, 0f);
        hip.localPosition = new Vector3(0f, Mathf.Lerp(0.86f, 0.5f, crouchBlend), 0f);

        float moving = grounded && state == State.Neutral ? Mathf.Abs(velocity.x) + Mathf.Abs(velocity.z) : 0f;
        float step = moving > 0.2f ? Mathf.Sin(Time.time * 11f) : Mathf.Sin(Time.time * 2f) * 0.2f;
        float thigh = step * 32f * (1f - crouchBlend) - 52f * crouchBlend;
        float shin = 100f * crouchBlend;
        float arm = -16f + step * -18f * (moving > 0.2f ? 1f : 0.15f);

        float strike = StrikePose();
        float armFarAngle = arm * 0.65f + 8f;
        float hipTwist = 0f;
        float hipLean = 0f;
        if (state == State.Attack)
        {
            if (current.limb == Limb.Arm)
            {
                // Positive Z rotation swings the arm FORWARD (the fighter faces +X).
                // The old negative swing values pointed the arm backwards, so use their magnitude.
                float reach = Mathf.Abs(current.swing) * 0.85f;
                if (stateTime < current.startup)
                {
                    // Wind-up: pull the punching arm back a little before it fires.
                    float t = stateTime / Mathf.Max(current.startup, 0.001f);
                    arm = Mathf.Lerp(-16f, -40f, t);
                }
                else
                {
                    // Snap forward, hold while active, then retract during recovery.
                    arm = Mathf.Lerp(-20f, reach, strike);
                }
                armFarAngle = 35f;          // other arm stays up as a guard
                hipTwist = -14f * strike;   // turn the shoulder into the punch
                hipLean = -5f * strike;     // lean slightly forward
            }
            else
                thigh = Mathf.Lerp(thigh, current.swing, strike);
        }
        else if (state == State.Win)
        {
            arm = -150f;
        }
        else if (state == State.Blockstun || (state == State.Neutral && HoldingBack() && grounded))
        {
            arm = -78f;
        }
        else if (state == State.Hitstun)
        {
            arm = 20f;
        }

        hip.localRotation = Quaternion.Euler(0f, hipTwist, hipLean);
        SetZ(armNear, arm);
        SetZ(armFar, armFarAngle);
        SetZ(thighNear, thigh);
        SetZ(thighFar, -thigh * 0.8f);
        SetZ(shinNear, shin);
        SetZ(shinFar, shin);
    }

    float StrikePose()
    {
        if (state != State.Attack)
            return 0f;
        if (stateTime < current.startup)
            return current.startup <= 0.001f ? 1f : (stateTime / current.startup) * 0.25f;
        if (stateTime < current.startup + current.active)
            return 1f;
        float rec = current.recovery <= 0.001f ? 1f : (stateTime - current.startup - current.active) / current.recovery;
        return 1f - Mathf.Clamp01(rec);
    }

    static void SetZ(Transform joint, float degrees)
    {
        if (joint != null)
            joint.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    Bounds HitBounds()
    {
        Vector3 facing = FacingRight ? Vector3.right : Vector3.left;
        Vector3 center = transform.position + Vector3.up * current.hitOffset.y + facing * current.hitOffset.x + Vector3.forward * current.hitOffset.z;
        return new Bounds(center, current.hitSize);
    }

    Bounds HurtBounds()
    {
        bool low = IsDucking() || state == State.Knockdown;
        Vector3 size = low ? new Vector3(0.62f, 0.95f, 0.85f) : new Vector3(0.55f, 1.7f, 0.85f);
        float y = low ? 0.5f : 0.95f;
        return new Bounds(transform.position + Vector3.up * y, size);
    }

    Stick Think(float dt)
    {
        Stick stick = default;
        if (Opponent == null)
            return stick;

        float dx = Opponent.transform.position.x - transform.position.x;
        float toward = dx >= 0f ? 1f : -1f;
        float dist = Mathf.Abs(dx);
        bool threat = Opponent.StrikeIncoming && dist < 2.5f && grounded;
        if (threat)
        {
            if (Opponent.IncomingHeight == AttackHeight.High && Random.value < 0.5f)
                stick.crouch = true;
            else if (Random.value < 0.28f)
                stick.z = Random.value < 0.5f ? -1f : 1f;
            else
                stick.x = -toward;
            return stick;
        }

        aiTimer -= dt;
        bool decide = aiTimer <= 0f;
        if (decide)
            aiTimer = Random.Range(0.3f, 0.78f);

        if (decide && grounded && dist < 1.85f && dist > 0.7f)
        {
            float roll = Random.value;
            if (roll < 0.26f) stick.lp = true;
            else if (roll < 0.46f) stick.lk = true;
            else if (roll < 0.6f) stick.hp = true;
            else if (roll < 0.72f) { stick.crouch = true; stick.lk = true; }
            else if (roll < 0.82f) { stick.crouch = true; stick.hk = true; }
            else if (roll < 0.92f) { stick.x = toward; stick.hp = true; }
            else stick.jump = true;
            return stick;
        }

        if (dist > 2.15f)
            stick.x = toward;
        else if (dist < 1.05f)
            stick.x = -toward;
        return stick;
    }

    Stick ReadHuman()
    {
        Stick stick = default;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (PlayerIndex == 0)
            {
                stick.x = (Hold(keyboard, Key.D) ? 1f : 0f) - (Hold(keyboard, Key.A) ? 1f : 0f);
                stick.z = (Hold(keyboard, Key.E) ? 1f : 0f) - (Hold(keyboard, Key.Q) ? 1f : 0f);
                stick.jump = Edge(keyboard, Key.W);
                stick.crouch = Hold(keyboard, Key.S);
                stick.lp = Edge(keyboard, Key.F);
                stick.hp = Edge(keyboard, Key.R);
                stick.lk = Edge(keyboard, Key.G);
                stick.hk = Edge(keyboard, Key.T);
            }
            else
            {
                stick.x = (Hold(keyboard, Key.RightArrow) ? 1f : 0f) - (Hold(keyboard, Key.LeftArrow) ? 1f : 0f);
                stick.z = (Hold(keyboard, Key.Period) ? 1f : 0f) - (Hold(keyboard, Key.Comma) ? 1f : 0f);
                stick.jump = Edge(keyboard, Key.UpArrow);
                stick.crouch = Hold(keyboard, Key.DownArrow);
                stick.lp = Edge(keyboard, Key.H) || Edge(keyboard, Key.Numpad1);
                stick.hp = Edge(keyboard, Key.Y) || Edge(keyboard, Key.Numpad4);
                stick.lk = Edge(keyboard, Key.J) || Edge(keyboard, Key.Numpad2);
                stick.hk = Edge(keyboard, Key.U) || Edge(keyboard, Key.Numpad5);
            }
        }

        if (Gamepad.all.Count > PlayerIndex)
        {
            Gamepad pad = Gamepad.all[PlayerIndex];
            float x = pad.leftStick.x.ReadValue();
            if (pad.dpad.left.isPressed) x = -1f;
            if (pad.dpad.right.isPressed) x = 1f;
            if (Mathf.Abs(x) > 0.2f)
                stick.x = Mathf.Clamp(x, -1f, 1f);
            if (pad.leftShoulder.isPressed) stick.z = -1f;
            if (pad.rightShoulder.isPressed) stick.z = 1f;
            if (pad.leftStick.y.ReadValue() > 0.65f || pad.dpad.up.wasPressedThisFrame)
                stick.jump = true;
            if (pad.leftStick.y.ReadValue() < -0.55f || pad.dpad.down.isPressed)
                stick.crouch = true;
            stick.lp |= pad.buttonWest.wasPressedThisFrame;
            stick.hp |= pad.buttonNorth.wasPressedThisFrame;
            stick.lk |= pad.buttonSouth.wasPressedThisFrame;
            stick.hk |= pad.buttonEast.wasPressedThisFrame;
        }

        stick.pressed = stick.lp || stick.hp || stick.lk || stick.hk || stick.jump || stick.crouch || Mathf.Abs(stick.x) > 0.2f || Mathf.Abs(stick.z) > 0.2f;
        return stick;
    }

    static bool Hold(Keyboard keyboard, Key key) => keyboard[key].isPressed;
    static bool Edge(Keyboard keyboard, Key key) => keyboard[key].wasPressedThisFrame;

    void BuildBody()
    {
        facingPivot = Empty("Facing", transform);
        visual = Empty("Visual", facingPivot);
        hip = Empty("Hip", visual);
        hip.localPosition = new Vector3(0f, 0.86f, 0f);

        Mesh(PrimitiveType.Cube, hip, new Vector3(0f, 0.34f, 0f), new Vector3(0.36f, 0.5f, 0.48f), style.torso);
        Transform head = Mesh(PrimitiveType.Sphere, hip, new Vector3(0.04f, 0.78f, 0f), Vector3.one * 0.32f, style.mask ? style.hair : style.skin);
        Mesh(PrimitiveType.Sphere, head, new Vector3(0.42f, 0.08f, 0.22f), Vector3.one * 0.22f, Color.white);
        Mesh(PrimitiveType.Sphere, head, new Vector3(0.42f, 0.08f, -0.22f), Vector3.one * 0.22f, Color.white);
        Mesh(PrimitiveType.Sphere, head, new Vector3(0.62f, 0.08f, 0.22f), Vector3.one * 0.12f, Color.black);
        Mesh(PrimitiveType.Sphere, head, new Vector3(0.62f, 0.08f, -0.22f), Vector3.one * 0.12f, Color.black);

        if (style.mask)
        {
            Mesh(PrimitiveType.Cube, head, new Vector3(-0.05f, 0.55f, 0.28f), new Vector3(0.18f, 0.28f, 0.12f), style.hair);
            Mesh(PrimitiveType.Cube, head, new Vector3(-0.05f, 0.55f, -0.28f), new Vector3(0.18f, 0.28f, 0.12f), style.hair);
            Mesh(PrimitiveType.Sphere, head, new Vector3(0.15f, 0.2f, 0.32f), Vector3.one * 0.16f, new Color(0.12f, 0.08f, 0.05f));
            Mesh(PrimitiveType.Sphere, head, new Vector3(-0.2f, 0.05f, -0.3f), Vector3.one * 0.14f, new Color(0.12f, 0.08f, 0.05f));
            Transform tail = Empty("Tail", hip);
            tail.localPosition = new Vector3(-0.22f, 0.05f, 0f);
            tail.localRotation = Quaternion.Euler(0f, 0f, 70f);
            Mesh(PrimitiveType.Capsule, tail, new Vector3(0f, 0.28f, 0f), new Vector3(0.08f, 0.28f, 0.08f), style.hair);
        }
        else
        {
            Mesh(PrimitiveType.Capsule, head, new Vector3(-0.55f, -0.15f, 0f), new Vector3(0.18f, 0.28f, 0.16f), style.hair);
        }

        armNear = Empty("ArmNear", hip);
        armNear.localPosition = new Vector3(0.08f, 0.5f, -0.28f);
        Mesh(PrimitiveType.Capsule, armNear, new Vector3(0f, -0.24f, 0f), new Vector3(0.12f, 0.24f, 0.12f), style.skin);
        Mesh(PrimitiveType.Sphere, armNear, new Vector3(0.04f, -0.5f, 0f), Vector3.one * 0.14f, style.gloves);
        armFar = Empty("ArmFar", hip);
        armFar.localPosition = new Vector3(0.08f, 0.5f, 0.28f);
        Mesh(PrimitiveType.Capsule, armFar, new Vector3(0f, -0.24f, 0f), new Vector3(0.12f, 0.24f, 0.12f), style.skin);
        Mesh(PrimitiveType.Sphere, armFar, new Vector3(0.04f, -0.5f, 0f), Vector3.one * 0.14f, style.gloves);
        if (style.mask)
        {
            Mesh(PrimitiveType.Cube, armNear, new Vector3(0f, -0.12f, 0f), new Vector3(0.16f, 0.08f, 0.16f), new Color(0.16f, 0.32f, 0.85f));
            Mesh(PrimitiveType.Cube, armFar, new Vector3(0f, -0.12f, 0f), new Vector3(0.16f, 0.08f, 0.16f), new Color(0.16f, 0.32f, 0.85f));
        }

        thighNear = Empty("ThighNear", hip);
        thighNear.localPosition = new Vector3(0f, -0.02f, -0.12f);
        Mesh(PrimitiveType.Capsule, thighNear, new Vector3(0f, -0.2f, 0f), new Vector3(0.15f, 0.2f, 0.15f), style.legs);
        shinNear = Empty("ShinNear", thighNear);
        shinNear.localPosition = new Vector3(0f, -0.4f, 0f);
        Mesh(PrimitiveType.Capsule, shinNear, new Vector3(0f, -0.18f, 0f), new Vector3(0.12f, 0.18f, 0.12f), style.boots);
        Mesh(PrimitiveType.Cube, shinNear, new Vector3(0.1f, -0.36f, 0f), new Vector3(0.2f, 0.08f, 0.12f), style.boots);

        thighFar = Empty("ThighFar", hip);
        thighFar.localPosition = new Vector3(0f, -0.02f, 0.12f);
        Mesh(PrimitiveType.Capsule, thighFar, new Vector3(0f, -0.2f, 0f), new Vector3(0.15f, 0.2f, 0.15f), style.legs);
        shinFar = Empty("ShinFar", thighFar);
        shinFar.localPosition = new Vector3(0f, -0.4f, 0f);
        Mesh(PrimitiveType.Capsule, shinFar, new Vector3(0f, -0.18f, 0f), new Vector3(0.12f, 0.18f, 0.12f), style.boots);
        Mesh(PrimitiveType.Cube, shinFar, new Vector3(0.1f, -0.36f, 0f), new Vector3(0.2f, 0.08f, 0.12f), style.boots);
    }

    static Transform Empty(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static Transform Mesh(PrimitiveType type, Transform parent, Vector3 localPos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = type.ToString();
        Collider collider = go.GetComponent<Collider>();
        if (collider != null)
            Destroy(collider);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        var renderer = go.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = FightArt.Shared(color);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = true;
        return go.transform;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;
        Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.9f);
        Bounds hurt = HurtBounds();
        Gizmos.DrawWireCube(hurt.center, hurt.size);
        if (state == State.Attack && ActiveNow())
        {
            Gizmos.color = Color.red;
            Bounds hit = HitBounds();
            Gizmos.DrawWireCube(hit.center, hit.size);
        }
    }

    static AttackDef Define(AttackId id)
    {
        switch (id)
        {
            case AttackId.LightPunch:
                return Hit(0.07f, 0.06f, 0.16f, 8f, 0.30f, 0.16f, 3.4f, 0f, 0.5f, false, AttackHeight.High, Limb.Arm, -110f, new Vector3(0.62f, 1.32f, 0f), new Vector3(0.55f, 0.26f, 0.55f));
            case AttackId.HeavyPunch:
                return Hit(0.15f, 0.07f, 0.30f, 16f, 0.42f, 0.26f, 5.2f, 0f, 1.4f, false, AttackHeight.High, Limb.Arm, -120f, new Vector3(0.74f, 1.28f, 0f), new Vector3(0.7f, 0.3f, 0.6f));
            case AttackId.LightKick:
                return Hit(0.09f, 0.07f, 0.18f, 10f, 0.32f, 0.18f, 3.8f, 0f, 0.8f, false, AttackHeight.Mid, Limb.Leg, -95f, new Vector3(0.72f, 0.75f, 0f), new Vector3(0.7f, 0.32f, 0.55f));
            case AttackId.HeavyKick:
                return Hit(0.17f, 0.08f, 0.34f, 17f, 0.46f, 0.28f, 5.6f, 0f, 1.6f, false, AttackHeight.Mid, Limb.Leg, -105f, new Vector3(0.86f, 0.82f, 0f), new Vector3(0.82f, 0.36f, 0.6f));
            case AttackId.CrouchJab:
                return Hit(0.06f, 0.05f, 0.15f, 6f, 0.26f, 0.14f, 2.8f, 0f, 0.4f, false, AttackHeight.Low, Limb.Arm, -80f, new Vector3(0.58f, 0.48f, 0f), new Vector3(0.5f, 0.26f, 0.5f));
            case AttackId.LowKick:
                return Hit(0.10f, 0.07f, 0.20f, 11f, 0.32f, 0.18f, 3.6f, 0f, 0.9f, false, AttackHeight.Low, Limb.Leg, -72f, new Vector3(0.72f, 0.28f, 0f), new Vector3(0.72f, 0.26f, 0.55f));
            case AttackId.Sweep:
                return Hit(0.18f, 0.08f, 0.38f, 15f, 0.2f, 0.24f, 6.2f, 0f, 1.8f, true, AttackHeight.Low, Limb.Leg, -88f, new Vector3(0.9f, 0.24f, 0f), new Vector3(0.95f, 0.28f, 0.6f));
            case AttackId.Launcher:
                return Hit(0.16f, 0.08f, 0.36f, 14f, 0.55f, 0.26f, 2.2f, 8.4f, 0.8f, false, AttackHeight.Mid, Limb.Arm, -145f, new Vector3(0.58f, 1.4f, 0f), new Vector3(0.6f, 0.5f, 0.55f));
            case AttackId.JumpPunch:
                return Hit(0.08f, 0.12f, 0.18f, 12f, 0.36f, 0.18f, 3.2f, 0f, 0f, false, AttackHeight.Mid, Limb.Arm, -105f, new Vector3(0.62f, 1.05f, 0f), new Vector3(0.6f, 0.4f, 0.55f));
            default:
                return Hit(0.10f, 0.12f, 0.22f, 14f, 0.4f, 0.22f, 4.4f, 0f, 0f, false, AttackHeight.Mid, Limb.Leg, -100f, new Vector3(0.78f, 0.7f, 0f), new Vector3(0.78f, 0.4f, 0.6f));
        }
    }

    static AttackDef Hit(float startup, float active, float recovery, float damage, float hitstun, float blockstun, float push, float launch, float lunge, bool knockdown, AttackHeight height, Limb limb, float swing, Vector3 offset, Vector3 size)
    {
        return new AttackDef
        {
            startup = startup,
            active = active,
            recovery = recovery,
            damage = damage,
            hitstun = hitstun,
            blockstun = blockstun,
            push = push,
            launch = launch,
            lunge = lunge,
            knockdown = knockdown,
            height = height,
            limb = limb,
            swing = swing,
            hitOffset = offset,
            hitSize = size
        };
    }

    enum AttackId
    {
        None,
        LightPunch,
        HeavyPunch,
        LightKick,
        HeavyKick,
        CrouchJab,
        LowKick,
        Sweep,
        Launcher,
        JumpPunch,
        JumpKick
    }
}

public static class FightRules
{
    public const float ArenaX = 7.5f;
    public const float SideZ = 1.45f;
    public const float RoundTime = 60f;
    public const int WinsNeeded = 2;
}