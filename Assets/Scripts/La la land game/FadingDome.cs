using UnityEngine;
using System.Collections;
using static Unity.VisualScripting.Member;


public class FadingDome : MonoBehaviour
{
    public Renderer dome;
    public GameObject lamps;
    public float leverAngle = -50f;
    public float duration = 4f;
    bool used;

    [SerializeField] DomeSwitch DSwitch;

    void OnEnable()
    {
        if (DSwitch != null) DSwitch.DomeFade.AddListener(StartFade);
    }
    void OnDisable()
    {
        if (DSwitch != null) DSwitch.DomeFade.RemoveListener(StartFade);
    }

    void StartFade()
    {
        StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        used = true;
        if (lamps) lamps.SetActive(false);

        Material mat = dome.material;
        Color color = mat.color;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            color.a = 1f - t / duration;
            mat.color = color;
            yield return null;
        }
        dome.enabled = false;
    }
}
