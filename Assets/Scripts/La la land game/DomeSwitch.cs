using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class DomeSwitch : MonoBehaviour
{

    public UnityEvent DomeFade;
    public Transform player;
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
