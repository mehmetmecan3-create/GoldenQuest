using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float dayLength = 120f;

    private float timer;

    void Update()
    {
        if (sun == null)
            return;

        timer += Time.deltaTime;

        float angle = (timer / dayLength) * 360f;

        sun.transform.rotation =
            Quaternion.Euler(angle - 90f, 170f, 0f);

        float intensity = Mathf.Clamp01(
            Mathf.Sin(angle * Mathf.Deg2Rad)
        );

        sun.intensity = intensity;
    }
}
