using UnityEngine;
using UnityEngine.Events;

/// Mario-Galaxy style movement. Inherits PlayerControls, so it reuses
/// moveSpeed, jumpHeight, turnSpeed, cameraTransform and the WASD/Space input helpers.
/// Your hub keeps using plain PlayerControls.
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class GalaxyPlayerController : PlayerControls
{
    [Header("Galaxy")]
    [Tooltip("Planet-hopping jump height = jumpHeight * this.")]
    public float jumpHeightMultiplier = 4f;
    public float acceleration = 50f;
    [Range(0f, 1f)] public float airControl = 0.35f;
    public float groundCheckExtra = 0.25f;
    public LayerMask groundMask = ~0;
    [Tooltip("Outside every planet's range you fall with normal gravity (down). Falling this far below your last safe spot respawns you.")]
    public float respawnDepth = 50f;

    [SerializeField] DomeSwitch DSwitch;

    Rigidbody rb;
    CapsuleCollider capsule;
    Vector2 moveInput;
    bool jumpQueued;
    bool grounded;
    bool LeverSwitched = false;
    Vector3 lastSafePosition;

    public bool IsGrounded => grounded;

    Vector3 Velocity
    {
        get => rb.linearVelocity;
        set => rb.linearVelocity = value;
    }

    void OnEnable()
    {
        if (DSwitch != null) DSwitch.DomeFade.AddListener(GravitySwitched);
    }
    void OnDisable()
    {
        if (DSwitch != null) DSwitch.DomeFade.RemoveListener(GravitySwitched);
    }

    protected override void Awake()
    {
        base.Awake();

        // The CharacterController only works with a world-up capsule, so it is
        // switched off here; the Rigidbody + CapsuleCollider take over.
        controller.enabled = false;

        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        rb.useGravity = false;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        lastSafePosition = transform.position;
    }

    // Replaces the flat-world Update; input is only gathered here.
    protected override void Update()
    {
        moveInput = ReadMoveInput();
        if (JumpPressed()) jumpQueued = true;
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        Planet planet = Planet.FindInRange(rb.position);

        // Inside a planet's range: pulled toward it. Otherwise: normal flat-world gravity (down).
        Vector3 up = planet != null ? planet.UpAt(rb.position) : Vector3.up;
        float g = planet != null ? planet.gravity : Mathf.Abs(gravity);

        grounded = CheckGround(up);
        if (grounded) lastSafePosition = rb.position;

        if (planet == null && rb.position.y < lastSafePosition.y - respawnDepth)
        {
            rb.position = lastSafePosition + Vector3.up;
            Velocity = Vector3.zero;
            return;
        }

        // Camera-relative direction on the plane tangent to the planet
        Transform cam = cameraTransform != null ? cameraTransform : transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, up);
        if (forward.sqrMagnitude < 1e-4f) forward = Vector3.ProjectOnPlane(cam.up, up);
        forward.Normalize();
        Vector3 right = Vector3.Cross(up, forward);

        Vector3 desired = right * moveInput.x + forward * moveInput.y;
        if (desired.sqrMagnitude > 1f) desired.Normalize();
        desired *= moveSpeed;
        bool hasInput = moveInput.sqrMagnitude > 0.01f;

        // Split velocity into "along up" and "along the ground"
        Vector3 v = Velocity;
        Vector3 vertical = Vector3.Project(v, up);
        Vector3 lateral = v - vertical;

        if (grounded)
            lateral = Vector3.MoveTowards(lateral, desired, acceleration * dt);
        else if (hasInput) // no input in the air keeps your momentum, so you can fly between planets
            lateral = Vector3.MoveTowards(lateral, desired, acceleration * airControl * dt);

        vertical -= up * g * dt;

        if (jumpQueued && grounded)
        {
            if (LeverSwitched)
            {
                vertical = up * Mathf.Sqrt(2f * g * jumpHeight * jumpHeightMultiplier);
            }
            else
            {
                vertical = up * Mathf.Sqrt(2f * g * jumpHeight);
            }
        }   
        jumpQueued = false;

        Velocity = lateral + vertical;

        // Stand upright on the planet and face the movement direction
        Vector3 facing = hasInput ? desired : Vector3.ProjectOnPlane(transform.forward, up);
        if (facing.sqrMagnitude < 1e-4f) facing = Vector3.Cross(transform.right, up);
        Quaternion target = Quaternion.LookRotation(facing, up);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, 1f - Mathf.Exp(-turnSpeed * dt)));
    }

    bool CheckGround(Vector3 up)
    {
        float length = capsule.height * 0.5f * Mathf.Abs(transform.lossyScale.y) + groundCheckExtra;
        return Physics.Raycast(rb.position, -up, length, groundMask, QueryTriggerInteraction.Ignore);
    }

    void GravitySwitched()
    {
        LeverSwitched = true;
    }
}