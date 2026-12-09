using UnityEngine;
using UnityEngine.InputSystem;

/// Base controller for normal (flat-world) movement, e.g. your hub.
/// Behaviour is unchanged; members are now protected/virtual so other
/// controllers (like GalaxyPlayerController) can inherit and reuse them.
[RequireComponent(typeof(CharacterController))]
public class PlayerControls : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Optional")]
    [Tooltip("Assign the camera to move relative to where it looks.")]
    public Transform cameraTransform;
    public float turnSpeed = 12f;

    protected CharacterController controller;
    protected float verticalVelocity;

    protected virtual void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    /// WASD as a Vector2 (x = left/right, y = back/forward).
    protected Vector2 ReadMoveInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return Vector2.zero;

        float x = 0f, z = 0f;
        if (keyboard.aKey.isPressed) x -= 1f;
        if (keyboard.dKey.isPressed) x += 1f;
        if (keyboard.sKey.isPressed) z -= 1f;
        if (keyboard.wKey.isPressed) z += 1f;
        return new Vector2(x, z);
    }

    /// True on the frame Space is pressed.
    protected bool JumpPressed()
    {
        Keyboard keyboard = Keyboard.current;
        return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
    }

    protected virtual void Update()
    {
        Vector2 input = ReadMoveInput();

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        if (cameraTransform != null)
        {
            // Use only the camera's horizontal rotation
            Quaternion yaw = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);
            forward = yaw * Vector3.forward;
            right = yaw * Vector3.right;
        }

        // Normalize so diagonals aren't faster
        Vector3 move = (right * input.x + forward * input.y).normalized;

        // Face the movement direction
        if (move != Vector3.zero)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        // Jumping and gravity
        if (controller.isGrounded)
        {
            // Small downward force keeps the player grounded
            if (verticalVelocity < 0f) verticalVelocity = -2f;

            if (JumpPressed())
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * moveSpeed + Vector3.up * verticalVelocity;
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        // Stop rising when hitting a ceiling
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            verticalVelocity = 0f;
    }
}