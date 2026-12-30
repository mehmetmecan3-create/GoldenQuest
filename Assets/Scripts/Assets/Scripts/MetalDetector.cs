
using UnityEngine;

public class MetalDetector : MonoBehaviour
{
    public float detectionRange = 10f;

    private void Update()
    {
        Collider[] objects = Physics.OverlapSphere(
            transform.position,
            detectionRange
        );

        foreach (Collider obj in objects)
        {
            if (obj.CompareTag("Treasure"))
            {
                Debug.Log("GOLD DETECTED!");
            }
        }
    }
}
