using UnityEngine;
using UnityEngine.InputSystem;

/// Third-person camera that keeps the player's current "up" as its up.
/// Hold right mouse button (or use Left/Right arrows) to orbit.
public class GalaxyCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 8f;
    public float height = 3f;
    public float followSpeed = 8f;
    public float mouseSensitivity = 0.2f;
    public float keyTurnSpeed = 90f;

    Vector3 smoothUp = Vector3.up;
    Vector3 viewForward = Vector3.forward;

    void Start()
    {
        if (target == null) return;
        smoothUp = target.up;
        viewForward = Vector3.ProjectOnPlane(target.forward, smoothUp).normalized;
        transform.position = target.position - viewForward * distance + smoothUp * height;
    }

    void LateUpdate()
    {
        if (target == null) return;
        float dt = Time.deltaTime;

        smoothUp = Vector3.Slerp(smoothUp, target.up, 1f - Mathf.Exp(-followSpeed * dt)).normalized;

        float yaw = 0f;
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
            yaw += mouse.delta.ReadValue().x * mouseSensitivity;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.rightArrowKey.isPressed) yaw += keyTurnSpeed * dt;
            if (kb.leftArrowKey.isPressed) yaw -= keyTurnSpeed * dt;
        }

        // Keep the view direction flat against the planet as "up" changes, then orbit
        viewForward = Vector3.ProjectOnPlane(viewForward, smoothUp);
        if (viewForward.sqrMagnitude < 1e-4f) viewForward = Vector3.ProjectOnPlane(target.forward, smoothUp);
        viewForward = (Quaternion.AngleAxis(yaw, smoothUp) * viewForward).normalized;

        Vector3 desiredPos = target.position - viewForward * distance + smoothUp * height;
        transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-followSpeed * dt));

        Vector3 lookAt = target.position + smoothUp;
        transform.rotation = Quaternion.LookRotation(lookAt - transform.position, smoothUp);
    }
}