using UnityEngine;

public class Treasure : MonoBehaviour
{
    public int goldValue = 100;
    public bool isCollected = false;

    public void Collect()
    {
        if (isCollected)
            return;

        isCollected = true;

        Debug.Log("Treasure found! Gold: " + goldValue);

        gameObject.SetActive(false);
    }
}
