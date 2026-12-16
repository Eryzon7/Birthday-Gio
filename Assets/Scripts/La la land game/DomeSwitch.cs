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
            DomeFade.Invoke();
        }
    }
    IEnumerator LeverFlip()
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
           // Lever.rotation = 1f - t / duration;
           // mat.color = color;
            yield return null;
        }
       // dome.enabled = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
