
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float dayLength = 300f;

    private float timer;

    void Update()
    {
        if (sun == null || dayLength <= 0f)
            return;

        timer += Time.deltaTime;

        float angle = (timer / dayLength) * 360f;

        sun.transform.rotation =
            Quaternion.Euler(angle - 90f, 170f, 0f);

        float daylight = Mathf.Clamp01(
            Vector3.Dot(
                sun.transform.forward,
                Vector3.down
            )
        );

        sun.intensity = daylight;
    }
}
