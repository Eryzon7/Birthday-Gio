using UnityEngine;
using System.Collections;


public class FadingDome : MonoBehaviour
{

    public Renderer dome;
    public GameObject lamps;
    public Transform lever;
    public float leverAngle = -50f;
    public float duration = 4f;
    bool used;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Fade()
    {
        used = true;
        if (lever) lever.rotation = Quaternion.AngleAxis(leverAngle, Vector3.right) * lever.rotation;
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
