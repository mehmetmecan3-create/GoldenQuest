using UnityEngine;

public class MetalDetector : MonoBehaviour
{
    public Transform treasure;

    public float detectionRange = 15f;
    public float minSignalInterval = 0.15f;
    public float maxSignalInterval = 2f;

    private float nextSignal;

    void Update()
    {
        if (treasure == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            treasure.position
        );

        if (distance > detectionRange)
            return;

        float intensity = 1f -
            (distance / detectionRange);

        float interval = Mathf.Lerp(
            maxSignalInterval,
            minSignalInterval,
            intensity
        );

        if (Time.time >= nextSignal)
        {
            Debug.Log("METAL DETECTED! Strength: "
                + intensity.ToString("F2"));

            nextSignal = Time.time + interval;
        }
    }
}
