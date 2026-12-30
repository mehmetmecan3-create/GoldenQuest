
using UnityEngine;

public class DigSystem : MonoBehaviour
{
    public float digRange = 3f;
    public KeyCode digKey = KeyCode.E;

    void Update()
    {
        if (Input.GetKeyDown(digKey))
        {
            Dig();
        }
    }

    void Dig()
    {
        RaycastHit hit;

        if (Physics.Raycast(
            transform.position,
            transform.forward,
            out hit,
            digRange))
        {
            if (hit.collider.CompareTag("Treasure"))
            {
                Debug.Log("TREASURE FOUND!");
                hit.collider.gameObject.SetActive(false);
            }
        }
    }
}
