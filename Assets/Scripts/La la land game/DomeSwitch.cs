using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.Controls.AxisControl;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class DomeSwitch : MonoBehaviour
{

    public UnityEvent DomeFade;
    public Transform player;
    public Transform Lever;
    public float duration = 2f;
    public float range = 2.5f;
    

    void Update()
    {
        if (player == null || Keyboard.current == null) return;

        bool inRange = Vector3.Distance(player.position, transform.position) <= range;

        if (inRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("Button pressed!");
            StartCoroutine(LeverFlip());
        }
    }
    IEnumerator LeverFlip()
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float angle = Mathf.Lerp(-70f, 70f, t / duration);
            Lever.localRotation = Quaternion.Euler(angle, 0f, 0f);
            yield return null;
        }

        Lever.localRotation = Quaternion.Euler(70f, 0f, 0f); // end exactly at 70
        DomeFade.Invoke();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
